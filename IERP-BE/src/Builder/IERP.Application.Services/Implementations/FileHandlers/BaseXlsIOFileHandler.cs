using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.Implementation;
using System.Data;
using System.Globalization;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.Dependency;
using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Services.Helpers;

namespace IERP.Application.Services.Implementations.FileHandlers
{
    public class BaseXlsIOFileHandler
    {
        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly ILogger _logger;
        protected readonly IApiSession _currentSession;

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public BaseXlsIOFileHandler(
            IMenoryCacheManager menoryCacheManager,
            IApiSession currentSession,
            ILogger logger)
        {
            _logger = logger;
            _menoryCacheManager = menoryCacheManager;
            _currentSession = currentSession;
        }

        public DataTable ReadDataFromFile(
            IFormFile xlsxFile,
            string filePath,
            int sheetIndex = 1,
            Dictionary<string, string>? dicPropertiesMaps = null)
        {
            var dataTable = new DataTable();
            var replateColumnConter = 0;
            var configColumnConter = dicPropertiesMaps.Count();

            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite))
            {
                xlsxFile.CopyTo(fileStream);
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    IApplication application = excelEngine.Excel;
                    fileStream.Position = 0;
                    IWorkbook workbook = application.Workbooks.Open(fileStream, ExcelOpenType.Automatic, ExcelParseOptions.Default);
                    var worksheet = workbook.Worksheets[0];
                    worksheet.UsedRangeIncludesFormatting = false;
                    worksheet.ExportDataTableEvent += (ExportDataTableEventArgs e) =>
                    {
                        if (e.CellRange.HasDateTime)
                        {
                            e.DataTableValue = e.CellRange.DateTime.ToString("dd/MM/yyyy");
                        }
                    };
                    try
                    {
                        dataTable = worksheet.ExportDataTable(worksheet.UsedRange, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues | ExcelExportDataTableOptions.ColumnNames);
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, $"Error at: UploadTemplateDetailAsync, Detail: {e}");
                        fileStream.Dispose();
                        throw new BusinessException(e.Message.ReplaceErrorMessage(dicPropertiesMaps), AppErrorCode.INVALID_DATA_FILE);
                    }
                    var dtColumns = dataTable.Columns;
                    foreach (DataColumn col in dtColumns)
                    {
                        var strColumnName = col.ColumnName.Trim();
                        if (dicPropertiesMaps.ContainsKey(strColumnName))
                        {
                            col.ColumnName = dicPropertiesMaps.GetValueOrDefault(strColumnName);
                            replateColumnConter++;
                        }
                    }
                    if (replateColumnConter != configColumnConter)
                        throw new BusinessException(string.Format("Không đúng cấu trúc file mẫu {0}.", xlsxFile.FileName), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);

                    fileStream.Dispose();
                    excelEngine.Dispose();
                }
            }

            return dataTable;
        }

        protected DataTable UnpivotDataTable(DataTable pivoted, List<(string, Type)> fixedColumns, List<(string, Type)> newColumns, List<string> filterColumns = null)
        {
            string[] columnNames = pivoted.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
            var dataViews = pivoted.AsDataView();

            DataView dataViewCustomers = new DataView();

            var unpivoted = new DataTable("unpivot");
            var allNewTableColumns = fixedColumns.Concat(newColumns);
            foreach (var daColumn in allNewTableColumns)
            {
                unpivoted.Columns.Add(daColumn.Item1, daColumn.Item2);
            }
            for (int r = 0; r < pivoted.Rows.Count; r++)
            {
                for (int c = fixedColumns.Count(); c < columnNames.Length; c++)
                {
                    var value = pivoted.Rows[r][c]?.ToString();
                    var createRowParams = new List<object>();
                    for (int rowIdx = 0; rowIdx < fixedColumns.Count; rowIdx++)
                    {
                        createRowParams.Add(pivoted.Rows[r][rowIdx]);
                    }
                    createRowParams.Add(columnNames[c]);
                    createRowParams.Add(value);
                    unpivoted.Rows.Add(createRowParams.ToArray());
                }
            }
            return unpivoted;
        }

        protected DataSet GetValidateData<TDbContext>(IUnitOfWork<TDbContext> unitOfWork, XlsxReaderConfig readerConfig, Dictionary<string, string>? dicFilterParams = null)
            where TDbContext : BaseDbContext
        {
            DataSet ds = new DataSet();
            if (!(readerConfig.HasCheckDataIsValid || readerConfig.HasSetPropertyValue) || readerConfig.StoredProcedureName.IsNullOrWhiteSpace())
                return new DataSet(); ;

            if (dicFilterParams == null)
                dicFilterParams = new Dictionary<string, string>();

            var configParams = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(c => c.Type == readerConfig.SheetType);
            var dymcParams = new DynamicParameters();
            configParams.XlsxWriterSPParams.ForEach(c =>
            {
                string strParamValue;
                if (c.IsFromInput == true)
                    strParamValue = dicFilterParams.FirstOrDefault(x => string.Equals(x.Key, c.PropertyName, StringComparison.OrdinalIgnoreCase)).Value;
                else
                {
                    if (c.ParamName == "UserId")
                        strParamValue = _currentSession.UserId.ToString();
                    else
                        strParamValue = c.ParamValue;
                }
                switch (c.DataType)
                {
                    // case "string":
                    //     dymcParams.Add(c.ParamName, c.ParamValue, DbType.String);
                    //     break;
                    // case "bool":
                    //     dymcParams.Add(c.ParamName, Convert.ToBoolean(strParamValue), DbType.Boolean);
                    //     break;
                    // case "int":
                    //     dymcParams.Add(c.ParamName, Convert.ToInt32(strParamValue), DbType.Int32);
                    //     break;
                    // case "DateTime":
                    //     dymcParams.Add(c.ParamName, Convert.ToDateTime(strParamValue), DbType.DateTime2);
                    //     break;
                    // case "Guid":
                    //     dymcParams.Add(c.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                    //     break;
                    case "String":
                        dymcParams.Add(c.ParamName, strParamValue, DbType.String);
                        break;
                    case "Boolean":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
                        break;
                    case "Integer":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Interger":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Double":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Guid":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                        break;
                    case "DateTime":
                        Regex validateDateRegex = new Regex(RegexConstants.IntegerNumber);
                        if (strParamValue == null)
                            dymcParams.Add(c.ParamName, null, DbType.DateTime2);
                        else if (validateDateRegex.IsMatch(strParamValue))
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : long.Parse(strParamValue).FromUnixTimeStamp(), DbType.DateTime2);
                        else
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : DateTime.ParseExact(strParamValue, CommonConstants.DefaultDateTimeFormat, CultureInfo.CurrentCulture), DbType.DateTime2);
                        break;

                }
            });
            var results = unitOfWork.Connection.ExecuteReader(readerConfig.StoredProcedureName, dymcParams, commandTimeout: 60, commandType: CommandType.StoredProcedure);
            int readIndex = 0;
            do
            {
                DataTable dt = new DataTable();
                dt.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dt.Load(results);
                ds.Tables.Add(dt);
                readIndex++;
            } while (!results.IsClosed);
            return ds;
        }

        protected DataTable InitDataOfSheet<TDbContext>(IUnitOfWork<TDbContext> unitOfWork, Guid configId, string configType, string storedProcedureName, Dictionary<string, string> dicFilterParams, out DataSet dataSet)
             where TDbContext : BaseDbContext
        {
            DataSet ds = new DataSet();
            if (storedProcedureName.IsNullOrWhiteSpace())
            {
                dataSet = ds;
                return new DataTable();
            }

            if (dicFilterParams == null)
                dicFilterParams = new Dictionary<string, string>();

            var configParams = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .Where(c => c.Id == configId)
                                                  .SelectMany(x => x.XlsxWriterSPParams)
                                                  .OrderBy(c => c.SortOrder)
                                                  .ToList();

            var dymcParams = new DynamicParameters();
            configParams.ForEach(c =>
            {
                string strParamValue;
                if (c.IsFromInput == true)
                    strParamValue = dicFilterParams.FirstOrDefault(x => string.Equals(x.Key, c.PropertyName, StringComparison.OrdinalIgnoreCase)).Value;
                else
                {
                    if (c.ParamName == "UserId")
                        strParamValue = _currentSession.UserId.ToString();
                    else
                        strParamValue = c.ParamValue;
                }

                switch (c.DataType)
                {
                    case "String":
                        dymcParams.Add(c.ParamName, strParamValue, DbType.String);
                        break;
                    case "Boolean":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
                        break;
                    case "Integer":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Interger":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Double":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Guid":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                        break;
                    case "DateTime":
                        Regex validateDateRegex = new Regex(RegexConstants.IntegerNumber);
                        if (strParamValue == null)
                            dymcParams.Add(c.ParamName, null, DbType.DateTime2);
                        else if (validateDateRegex.IsMatch(strParamValue))
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : long.Parse(strParamValue).FromUnixTimeStamp(), DbType.DateTime2);
                        else
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : DateTime.ParseExact(strParamValue, CommonConstants.DefaultDateTimeFormat, CultureInfo.CurrentCulture), DbType.DateTime2);
                        break;
                }
            });
            
            var results = unitOfWork.Connection.ExecuteReader(storedProcedureName, dymcParams, commandTimeout: 60, commandType: CommandType.StoredProcedure);

            int readIndex = 0;
            do
            {
                DataTable dr = new DataTable();
                dr.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dr.Load(results);
                ds.Tables.Add(dr);
                readIndex++;
            } while (!results.IsClosed);
            dataSet = ds;
            return ds.Tables[0];
        }

        protected DataSet InitDataListInColumn<TDbContext>(IUnitOfWork<TDbContext> unitOfWork, Guid configId, string storedProcedureName, Dictionary<string, string> dicFilterParams)
             where TDbContext : BaseDbContext
        {
            if (storedProcedureName.IsNullOrWhiteSpace())
                return new DataSet();

            if (dicFilterParams == null)
                dicFilterParams = new Dictionary<string, string>();

            var configParams = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .Where(c => c.Id == configId)
                                                  .SelectMany(x => x.XlsxWriterSPParams)
                                                  .OrderBy(c => c.SortOrder)
                                                  .ToList();

            var dymcParams = new DynamicParameters();
            configParams.ForEach(c =>
            {
                string strParamValue;
                if (c.IsFromInput == true)
                    strParamValue = dicFilterParams.FirstOrDefault(x => string.Equals(x.Key, c.PropertyName, StringComparison.OrdinalIgnoreCase)).Value;
                else
                {
                    if (c.ParamName == "UserId")
                        strParamValue = _currentSession.UserId.ToString();
                    else
                        strParamValue = c.ParamValue;
                }

                switch (c.DataType)
                {
                    case "String":
                        dymcParams.Add(c.ParamName, strParamValue, DbType.String);
                        break;
                    case "Boolean":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
                        break;
                    case "Integer":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Interger":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Double":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Guid":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                        break;
                    case "DateTime":
                        Regex validateDateRegex = new Regex(RegexConstants.IntegerNumber);
                        if (strParamValue == null)
                            dymcParams.Add(c.ParamName, null, DbType.DateTime2);
                        else if (validateDateRegex.IsMatch(strParamValue))
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : long.Parse(strParamValue).FromUnixTimeStamp(), DbType.DateTime2);
                        else
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : DateTime.ParseExact(strParamValue, CommonConstants.DefaultDateTimeFormat, CultureInfo.CurrentCulture), DbType.DateTime2);
                        break;
                }
            });
            DataSet ds = new DataSet();
            var results = unitOfWork.Connection.ExecuteReader(storedProcedureName, dymcParams, commandTimeout: 60, commandType: CommandType.StoredProcedure);

            int readIndex = 0;
            do
            {
                DataTable dr = new DataTable();
                dr.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dr.Load(results);
                ds.Tables.Add(dr);
                readIndex++;
            } while (!results.IsClosed);
            return ds;
        }

        protected (string, Type) formatPivotColumnDateTime(string pivotColumn, Type columnType)
        {
            CultureInfo provider = CultureInfo.InvariantCulture;
            var monthOfYear = DateTime.ParseExact(pivotColumn, "dd/MM/yyyy HH:mm:ss", provider);
            var caption = "T" + new DateTime(monthOfYear.Year, monthOfYear.Month, 1).ToString("MMyyyy");
            return (caption, columnType);
        }

        protected object sumDecimalDataRow(IEnumerable<DataRow> dr, string columnName)
        {
            var dataDr = dr.Where(r => !r.Field<decimal?>(columnName).ToString().IsNullOrWhiteSpace());
            if (dataDr.Count() == 0)
                return DBNull.Value;

            return dataDr.Select(r => r.Field<decimal>(columnName)).Sum();
        }

        protected object sumDoubleDataRow(IEnumerable<DataRow> dr, string columnName)
        {
            var dataDr = dr.Where(r => !r.Field<double?>(columnName).ToString().IsNullOrWhiteSpace());
            if (dataDr.Count() == 0)
                return DBNull.Value;

            return dataDr.Select(r => r.Field<double>(columnName)).Sum();
        }

        protected Type getReaderDataType(string formatType)
        {
            return formatType switch
            {
                "DateTime" => typeof(DateTime),
                "Integer" => typeof(int),
                "Interger" => typeof(int),
                "Float" => typeof(double),
                _ => typeof(string)
            };
        }

        protected Type getReaderNullableDataType(string formatType)
        {
            return formatType switch
            {
                "DateTime" => typeof(DateTime?),
                "Integer" => typeof(int?),
                "Interger" => typeof(int?),
                "Float" => typeof(double?),
                _ => typeof(string)
            };
        }
    }
}
