using AutoMapper;
using Common.Extensions;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.Implementation;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Models.Common;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Services.Helpers;

namespace IERP.Application.Services.Implementations
{
    public class CFCodeService : ICFCodeService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly ILogger<CFCodeService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<CFCode> _cfCodeRepository => _coreUnitOfWork.GetRepository<CFCode>();

        private IRepository<TypeOfActivityDetail> _typeOfActivityDetailRepository => _coreUnitOfWork.GetRepository<TypeOfActivityDetail>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public CFCodeService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IMapper mapper,
            IApiSession currentSession,
            IMenoryCacheManager menoryCacheManager,
            ILogger<CFCodeService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _mapper = mapper;
            _logger = logger;
            _currentSession = currentSession;
            _menoryCacheManager = menoryCacheManager;
        }

        public async Task<bool> DeleteAsync(EntityTypeDto dto)
        {
            var cfCode = await _cfCodeRepository.Query(x => x.Type == dto.Type && x.Id == dto.Id).FirstOrDefaultAsync();
            if (cfCode == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _cfCodeRepository.DeleteAsync(cfCode);
            return await _coreUnitOfWork.CompleteAsync() > 0;
        }

        public async Task<IPagedResult<CFCodeDto>> FilterAsync(PagingDto pagingDto, CFCodeFilterDto filterDto)
        {
            int totalRow = 0;
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Type", filterDto.Type, DbType.String);
            parameters.Add("@CFGroup", filterDto.CFGroup, DbType.String);
            parameters.Add("@SearchKey", filterDto.SearchKey, DbType.String);
            parameters.Add("@PageNumber", pagingDto.PageNumber, DbType.Int32);
            parameters.Add("@PageSize", pagingDto.PageSize, DbType.Int32);
            parameters.Add("@TotalRow", totalRow, DbType.Int32, ParameterDirection.Output);
            var results = (await _coreUnitOfWork.Connection.QueryAsync<CFCode>(
                StoredProcedureName.FILTER_CFCODES,
                parameters,
                commandType: CommandType.StoredProcedure)).ToList();

            totalRow = parameters.Get<int>("@TotalRow");
            var result = new PagedResult<CFCodeDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = totalRow,
                Items = _mapper.Map<CFCodeDto[]>(results),
                TotalPages = (int)Math.Ceiling(totalRow / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<CFCodeDto> GetAsync(EntityTypeDto dto)
        {
            _logger.LogInformation("Begin: GetAsync");
            var cfCode = await _cfCodeRepository.Query(x => x.Type == dto.Type && x.Id == dto.Id).FirstOrDefaultAsync();
            if (cfCode == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<CFCodeDto>(cfCode);
        }

        public async Task<bool> ImportAsync(string type, UploadFileDto fileDto)
        {
            var readerConfig = _menoryCacheManager.GetXlsxReaderConfigs()
                                                  .Where(x => x.SheetType == TemplateUploadType.CFCode.ToString())
                                                  .FirstOrDefault();

            Dictionary<string, string> dicPropertiesMaps = readerConfig.XlsxReaderColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            var configColumnConter = dicPropertiesMaps.Count();
            var stream = fileDto.File.OpenReadStream();
            var filePath = Path.Combine($"{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);
            var replateColumnConter = 0;
            var dataTable = new DataTable();
            try
            {
                using (var fileStream = new FileStream(uploadFilePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    await fileDto.File.CopyToAsync(fileStream);
                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication application = excelEngine.Excel;
                        fileStream.Position = 0;
                        IWorkbook workbook = application.Workbooks.Open(fileStream, ExcelOpenType.Automatic, ExcelParseOptions.Default);
                        var worksheet = workbook.Worksheets[readerConfig.DataSheetIndex];
                        worksheet.UsedRangeIncludesFormatting = false;
                        worksheet.ExportDataTableEvent += (ExportDataTableEventArgs e) =>
                        {
                            if (e.CellRange.HasDateTime)
                            {
                                e.DataTableValue = e.CellRange.DateTime.ToString("dd/MM/yyyy");
                            }
                        };
                        dataTable = worksheet.ExportDataTable(worksheet.UsedRange, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues | ExcelExportDataTableOptions.ColumnNames);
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
                            throw new BusinessException(string.Format("Không đúng cấu trúc file mẫu {0}.", fileDto.File.FileName), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);


                        fileStream.Dispose();
                        excelEngine.Dispose();
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Error at: {nameof(ImportAsync)}, Detail: {e}");
                throw new BusinessException(e.Message.ReplaceErrorMessage(dicPropertiesMaps), AppErrorCode.INVALID_DATA_FILE);
            }
            if (dataTable.Rows.Count == 0)
            {
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            }
            var errors = ValidationDataHelper.ValidationData(dataTable, new DataSet(), _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                var showViErrors = errors.Select(x => x.ReplaceErrorMessage(dicPropertiesMaps));
                throw new BusinessException(string.Join(Environment.NewLine, showViErrors), AppErrorCode.INVALID_DATA_FILE);
            }
            var jsonData = dataTable.ToJsonString(isIgnoreNull: false);
            var cfCodes = jsonData.DeserializeObject<List<CFCode>>();
            var allNos = cfCodes.Select(x => new { x.No, x.Name }).ToList();
            var distinctNoList = allNos.Select(x => x.No).ToList();
            var dicObjectNos = allNos.GroupBy(x => x.No).Select(x => new { x.Key, CountItem = x.Count() }).ToList();
            if (dicObjectNos.Any(x => x.CountItem > 1))
            {
                var errorNos = dicObjectNos.Where(x => x.CountItem > 1).Select(x => x.Key).ToList();
                throw new BusinessException($"CFCode {string.Join(",", errorNos.ToArray())} already exists in the system!",
                    AppErrorCode.CFCODE_ALREADY_EXISTS,
                    errorNos.ToArray());
            }
            var existingCfCodes = await _cfCodeRepository.Query(x => distinctNoList.Contains(x.No)).Select(x => new { x.Id, x.No }).ToArrayAsync();
            if (existingCfCodes.Any())
            {
                throw new BusinessException($"CFCode {string.Join(",", existingCfCodes.Select(x => x.No).ToArray())} already exists in the system!",
                    AppErrorCode.CFCODE_ALREADY_EXISTS,
                    existingCfCodes.ToArray());
            }
            var errorLists = new List<string>();
            if (readerConfig.HasReplateValueConfig)
            {
                var itemHasReplates = readerConfig.XlsxReaderColumns.Where(x => x.HasReplateValueConfig).ToList();
                foreach (var column in itemHasReplates)
                {
                    var prop = typeof(CFCode).GetProperty(column.MapToProperyName);
                    var configTexts = _menoryCacheManager.GetConfigTexts()
                                                         .Where(x => x.ConfigOrder > 0 && x.ConfigGroup == column.ConfigTextGroup)
                                                         .ToList();

                    var validValues = configTexts.Select(x => x.DisplayText).ToList();
                    cfCodes.ForEach(cfCode =>
                    {
                        var sourceValue = prop.GetValue(cfCode)?.ToString();
                        if (!sourceValue.IsNullOrEmpty() && !validValues.Contains(sourceValue))
                            errorLists.Add($"{{{column.ColumnName}: \"{sourceValue}\"}} không hợp lệ");

                        var configValue = configTexts.FirstOrDefault(x => x.DisplayText == sourceValue);
                        if (configValue != null)
                            prop.SetValue(cfCode, configValue.ConfigValue);
                    });
                }
            }
            if (errorLists.Count() > 0)
            {
                throw new BusinessException(string.Join(Environment.NewLine, errorLists.Distinct().ToArray()), AppErrorCode.INVALID_DATA_FILE);
            }
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _cfCodeRepository.BulkInsertAsync(cfCodes, new Dictionary<string, object>()
                    {
                        { nameof(CFCode.Type), type
},
                    });
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    await transaction.CommitAsync();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ImportAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public async Task<bool> UpdateAsync(CFCodeUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var cfCode = await _cfCodeRepository.Query(o => o.Id == dto.Id).FirstOrDefaultAsync();
            if (cfCode == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var existingCfCode = await _cfCodeRepository.Query(o => o.No == dto.No.Trim() && o.Id != dto.Id).FirstOrDefaultAsync();
            if (existingCfCode != null)
                throw new BusinessException($"CFCode {dto.No} already exists in the system!", AppErrorCode.CFCODE_ALREADY_EXISTS, new string[] { dto.No });

            cfCode = _mapper.Map(dto, cfCode);
            await _cfCodeRepository.UpdateAsync(cfCode);
            _logger.LogInformation("End: UpdateAsync");
            return await _coreUnitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> CreateAsync(CFCodeCreateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var existingCfCode = await _cfCodeRepository.Query(o => o.No == dto.No).FirstOrDefaultAsync();
            if (existingCfCode != null)
            {
                throw new BusinessException($"CFCode {dto.No} already exists in the system!", AppErrorCode.CFCODE_ALREADY_EXISTS, new string[] { dto.No });
            }
            var cfCode = _mapper.Map<CFCode>(dto);
            await _cfCodeRepository.InsertAsync(cfCode);
            _logger.LogInformation("End: UpdateAsync");
            return await _coreUnitOfWork.CompleteAsync() > 0;
        }

        public async Task<FileDescription> DownloadTemplateAsync()
        {

            _logger.LogInformation("Begin: DownloadTemplateAsync");
            var sheetConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                 .Where(x => x.Type == TemplateUploadType.CFCode.ToString())
                                                 .FirstOrDefault();

            string fileName = sheetConfig.FileName;
            if (fileName.IsNullOrWhiteSpace())
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            var dataOfList = await _typeOfActivityDetailRepository.Query()
                                                                  .OrderBy(x => x.SortOrder)
                                                                  .Select(x => x.ActionName)
                                                                  .ToArrayAsync();
            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 9;

                var workSheet = workbook.Worksheets.Create("InitData");
                for (int idx = 0; idx < dataOfList.Length; idx++)
                    workSheet[$"A{idx + 1}"].Value = dataOfList[idx];

                var actionDetail = sheetConfig.XlsxWriterColumns.FirstOrDefault(x => x.ColumnName == "ActionDetail");
                actionDetail.DataListFromFomular = $"=InitData!$A$1:$A${dataOfList.Length}";
                actionDetail.IsDataList = true;

                DataTable dataTable;
                if (sheetConfig.HasDataInitialization)
                    dataTable = InitDataOfSheet(sheetConfig.Id, XlsxConfigType.Writer, sheetConfig.StoredProcedureName);
                else
                    dataTable = DataTableHelper.FakeDataOfSheet(sheetConfig.XlsxWriterColumns);

                workbook.CreateSheet(sheetConfig.SheetName, dataTable, sheetConfig.XlsxWriterColumns, out string logDataRange, sheetConfig.HasUseColumnCaption, sheetConfig.HasUseComment);

                var sheetData = workbook.Worksheets[sheetConfig.SheetName];
                sheetData.Move(0);

                workSheet.Visibility = WorksheetVisibility.Hidden;
                workbook.SaveAs(ms);
                ms.Position = 0;
                excelEngine.Dispose();
            }
            var fileResult = new FileDescription
            {
                ContentType = CommonConstants.XlsxContentType,
                Data = ms.ToArray(),
                FileName = fileName
            };
            _logger.LogInformation("End: DownloadTemplateAsync");
            return fileResult;
        }

        private DataTable InitDataOfSheet(Guid configId, string configType, string storedProcedureName)
        {
            if (storedProcedureName.IsNullOrWhiteSpace())
                return new DataTable();

            var configParams = _menoryCacheManager.GetParamsConfig(configId);
            var dymcParams = new DynamicParameters();
            configParams.ForEach(c =>
            {
                string strParamValue = c.ParamValue;
                switch (c.DataType)
                {
                    case "String":
                        dymcParams.Add(c.ParamName, strParamValue, DbType.String);
                        break;
                    case "Boolean":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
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
            var results = _coreUnitOfWork.Connection.ExecuteReader(storedProcedureName, dymcParams, commandTimeout: 60, commandType: CommandType.StoredProcedure);
            int readIndex = 0;
            do
            {
                DataTable dr = new DataTable();
                dr.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dr.Load(results);
                ds.Tables.Add(dr);
                readIndex++;
            } while (!results.IsClosed);
            return ds.Tables[0];
        }

        public static DataTable FakeDataOfSheet(IEnumerable<XlsxWriterColumn> xlsxWriterColumns, int fakeRowNumber = 5)
        {
            DataTable dataTable = new DataTable();
            xlsxWriterColumns.ForEach(x =>
            {
                dataTable.Columns.Add(x.ColumnName, ExcelHelper.GetColumnDataType(x.ColumnDataType));
            });
            for (int i = 0; i < 5; i++)
                dataTable.Rows.Add();

            return dataTable;
        }

        public async Task<bool> DeleteAllAsync(string type)
        {
            _logger.LogInformation("Begin: DeleteAllAsync");
            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _cfCodeRepository.Query(x => x.Type == type)
                                     .ExecuteUpdate(p => p.SetProperty(x => x.IsDeleted, x => true)
                                                          .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                          .SetProperty(x => x.ModifiedAt, x => dateNow));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: DeleteAllAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }


    }
}
