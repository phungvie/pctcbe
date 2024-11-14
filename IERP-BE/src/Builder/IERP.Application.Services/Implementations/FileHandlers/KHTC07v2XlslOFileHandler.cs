using AutoMapper;
using Common.Extensions;
using FastMember;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SqlKata.Execution;
using Syncfusion.XlsIO;
using Syncfusion.Drawing;
using System.Data;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.EntityInterface;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Helpers;
using IERP.Common.Libraries.DynamicFactory;
using IERP.Common.Models.External;
using IERP.Common.Models.Main;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Services.Helpers;
using NetJson = Newtonsoft.Json;
using NReco.PivotData;

namespace IERP.Application.Services.Implementations.FileHandlers
{
    public class KHTC07v2XlslOFileHandler : BaseXlsIOFileHandler, IXlsIOFileHandler
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        // private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IDataPermissionService _dataPermissionService;

        private readonly ILogger<CommonXlsIOFileHandler> _logger;

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private IRepository<KHTC07CashOutflow> _khtc07DetailRepository => _coreUnitOfWork.GetRepository<KHTC07CashOutflow>();

        private IRepository<VCFCodeBPC> _vcfCodeBPCRepository => _externalUnitOfWork.GetRepository<VCFCodeBPC>();

        public KHTC07v2XlslOFileHandler(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IUnitOfWork<ExternalDbContext> externalUnitOfWork,
            IDataPermissionService dataPermissionService,
            IMenoryCacheManager menoryCacheManager,
            IApiSession currentSession,
            ILogger<CommonXlsIOFileHandler> logger,
            IMapper mapper) : base(menoryCacheManager, currentSession, logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _externalUnitOfWork = externalUnitOfWork;
            _menoryCacheManager = menoryCacheManager;
            _dataPermissionService = dataPermissionService;
            _mapper = mapper;
            // _currentSession = currentSession;
            _logger = logger;
        }

        public async Task<DataFromFileResDto> GetDataFromXlsxFileAsync(IFormFile xlsxFile, string templateType, Type typeOfEntity, ReportPeriod? reportPeriod = null, Dictionary<string, string>? dicFilterParams = null)
        {
            _logger.LogInformation("Begin: GetDataFromXlsxFileAsync");
            ExcelHelper.ValidateXlsxFile(xlsxFile);
            var readerConfig = _menoryCacheManager.GetXlsxReaderConfigs().FirstOrDefault(x => x.SheetType == templateType);
            if (readerConfig == null)
                throw new BusinessException($"Cannot find config xlsx reader of template {templateType}", AppErrorCode.CAN_NOT_FIND_XLSX_CONFIG);
            Type typeOfListResult = typeof(List<>).MakeGenericType(typeOfEntity);

            var stream = xlsxFile.OpenReadStream();
            var filePath = Path.Combine($"{templateType}-{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);
            var readerColumns = BuildReaderColumns(reportPeriod, readerConfig.XlsxReaderColumns.ToList());
            Dictionary<string, string> dicPropertiesMaps = readerColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            DataTable dtFromFile = ReadDataFromFile(xlsxFile, uploadFilePath, readerConfig.DataSheetIndex, dicPropertiesMaps);
            var importData = dtFromFile.DefaultView.ToTable(true, dicPropertiesMaps.Select(x => x.Value).ToArray());
            var noRenderColumns = readerColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var fixedColumns = new List<(string, Type)>();
            dtFromFile.Columns.Add(new DataColumn("CFCodeId", typeof(Guid)));
            dtFromFile.Columns.Add(new DataColumn("ShoppingCentreId", typeof(Guid)));
            DataSet dsValidation = GetValidateData(_coreUnitOfWork, readerConfig);
            if (dtFromFile.Rows.Count == 0)
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            var errors = ValidationDataHelper.ValidationData(dtFromFile, dsValidation, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                var showViErrors = errors.Select(x => x.ReplaceErrorMessage(dicPropertiesMaps));
                throw new BusinessException(string.Join(Environment.NewLine, showViErrors), AppErrorCode.INVALID_DATA_FILE);
            }
            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.KHTC07Report);
            var shoppingCentres = await _shoppingCentreRepository.Query(x => shoppingCentreIds.Contains(x.Id)).Select(x => new { x.Id, x.Name, x.No }).ToListAsync();
            var dataShopFromFiles = (from row in dtFromFile.AsEnumerable()
                                     select new
                                     {
                                         ShoppingCentreNo = row.Field<string>("ShoppingCentreNo"),
                                         ShoppingCentreName = row.Field<string>("ShoppingCentreName")
                                     }).Distinct().ToList();
            var notPers = dataShopFromFiles.ExceptBy(shoppingCentres.Select(x => x.No), sp => sp.ShoppingCentreNo).ToList();
            if (notPers.Any())
            {
                var errorStrs = notPers.Select(x => $"{{Mã TTTM = {x.ShoppingCentreNo};Tên TTTM = {x.ShoppingCentreName}}}").ToArray();
                throw new BusinessException(string.Format("Không được phép tạo dữ liệu cho {0}.", string.Join(";", errorStrs)), AppErrorCode.INVALID_DATA_FILE);
            }
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = readerConfig.XlsxReaderSetProperties.Where(x => x.XlsxReaderConfigId == readerConfig.Id).ToList();
                string[] columnNames = dtFromFile.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
                var configColumns = setDataColumns.Select(x => x.ToProperyName).Distinct().ToList();
                var missingColumns = configColumns.Except(columnNames).ToArray();
                missingColumns.ForEach(cl =>
                {
                    dtFromFile.Columns.Add(new DataColumn(cl));
                });
                ValidationDataHelper.SetPropertyData(dtFromFile, dsValidation, setDataColumns);
            }
            var jsonData = dtFromFile.ToJsonString(isIgnoreNull: false);
            _logger.LogInformation("End: GetDataFromXlsxFileAsync");
            object dataRes;
            try
            {
                dataRes = NetJson.JsonConvert.DeserializeObject(jsonData, typeOfListResult);
            }
            catch (Exception error)
            {
                throw new BusinessException(error.Message.ReplaceErrorMessage(dicPropertiesMaps), AppErrorCode.INVALID_DATA_FILE);
            }
            return new DataFromFileResDto()
            {
                FileName = xlsxFile.FileName,
                FilePath = filePath,
                Data = dataRes
            };
        }

        private IEnumerable<XlsxReaderColumn> BuildReaderColumns(ReportPeriod reportPeriod, List<XlsxReaderColumn> readerConfigColumns)
        {
            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var readerColumns = readerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = readerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var columnHeader = (XlsxReaderColumn)renderColumn.Clone();
            columnHeader.ColumnName = "T" + periodDate.ToString("MM/yy");
            readerColumns.Add(columnHeader);
            return readerColumns;
        }

        private IEnumerable<XlsxWriterColumn> BuildWriterColumns(ReportPeriod reportPeriod, List<XlsxWriterColumn> writerConfigColumns)
        {
            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var writeColumns = writerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = writerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var maxIndex = writeColumns.Select(x => x.ColumnIndex).Max() + 1;
            var columnHeaderCaption = "T" + new DateTime(periodDate.Year, periodDate.Month, 1).ToString(renderColumn.RenderColumnFormatStr);
            var columnHeader = (XlsxWriterColumn)renderColumn.Clone();
            columnHeader.ColumnCaption = columnHeaderCaption;
            columnHeader.ColumnName = columnHeaderCaption;
            columnHeader.ColumnIndex = maxIndex++;
            columnHeader.ColumnCaptionColor = "255,255,0";
            writeColumns.Add(columnHeader);

            var beginOfYear = new DateTime(reportPeriod.Year, 1, 1);
            var endOfYear = new DateTime(reportPeriod.Year, 12, 31);
            var rangOfMonths = DateTimeHelper.MonthOfRanges(beginOfYear, endOfYear);

            rangOfMonths.ForEach(mth =>
            {
                var columnHeaderCaption = "NS" + new DateTime(mth.Year, mth.Month, 1).ToString(renderColumn.RenderColumnFormatStr);
                var columnHeader = (XlsxWriterColumn)renderColumn.Clone();
                columnHeader.ColumnCaption = columnHeaderCaption;
                columnHeader.ColumnName = columnHeaderCaption;
                columnHeader.ColumnIndex = maxIndex++;
                columnHeader.HasDataInitialization = true;
                columnHeader.DataPropertyName = columnHeaderCaption;
                columnHeader.ColumnCaptionColor = "220,220,220";
                writeColumns.Add(columnHeader);
            });
            return writeColumns;
        }

        public async Task<(string fileName, MemoryStream file)> GetXlsxTemplateFileAsync(string templateType, Type typeOfEntity, Dictionary<string, string>? dicFilterParams = null, ReportPeriod? reportPeriod = null)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == templateType);
            string fileName = writerConfig.FileName;
            if (fileName.IsNullOrWhiteSpace())
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            if (dicFilterParams == null)
                dicFilterParams = new Dictionary<string, string>();

            var writerColumns = writerConfig.XlsxWriterColumns.ToList();
            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.KHTC07Report);
            var shoppingCentres = await _shoppingCentreRepository.Query(x => shoppingCentreIds.Contains(x.Id)).Select(x => new { x.Id, x.Name, x.No }).ToListAsync();
            var shoppingNos = shoppingCentres.OrderBy(x => x.No).Select(x => x.No).ToList();
            var writeColumns = BuildWriterColumns(reportPeriod, writerColumns);

            _externalUnitOfWork.Context.CreateObjectNoTempTable($"#{nameof(TempNoQueryData)}", shoppingNos);
            var query = from bpc in _vcfCodeBPCRepository.Query()
                        join objNo in _externalUnitOfWork.Context.TempObjectNos.AsQueryable() on bpc.ShoppingCentreNo equals objNo
                        where bpc.Year == reportPeriod.Year
                        select bpc;
            var bpcDatas = await query.ToListAsync();
            _externalUnitOfWork.Context.DeleteTempTable($"#{nameof(TempNoQueryData)}");

            var pivotDataSource = bpcDatas.GroupBy(x => new { x.ShoppingCentreNo, x.ShoppingCentreName, x.CFCodeNo, x.CFCodeName, x.BPCAccountCode, x.BPCAccountName, x.Year, x.Month })
                                    .Select(x => new
                                    {
                                        x.Key.ShoppingCentreNo,
                                        x.Key.ShoppingCentreName,
                                        x.Key.CFCodeNo,
                                        x.Key.CFCodeName,
                                        BPCNo = x.Key.BPCAccountCode,
                                        BPCName = x.Key.BPCAccountName,
                                        MonthOfYear = "NS" + new DateTime(x.Key.Year, x.Key.Month, 1).ToString("MM/yy"),
                                        TotalAmount = x.Select(s => s.Amount).DefaultIfEmpty().Sum()
                                    })
                                    .ToList();

            var fixedColumns = writerColumns.Where(x => x.IsRenderColumn == false)
                                            .OrderBy(x => x.ColumnIndex)
                                            .Select(x => x.ColumnName)
                                            .ToList();

            var dataColumns = fixedColumns.Select(col => col).ToList();
            dataColumns.Add("MonthOfYear");
            DataTable dtSource = new DataTable();
            using (var reader = ObjectReader.Create(pivotDataSource))
            {
                dtSource.Load(reader);
            }
            var pivotData = new PivotData(
                dataColumns.ToArray(),
                new SumAggregatorFactory("TotalAmount"),
                new DataTableReader(dtSource));

            var pvtTbl = new PivotTable(
                fixedColumns.ToArray(),
                new[] { "MonthOfYear" },
                pivotData);

            DataTable pivoted = new DataTable();
            pvtTbl.Rows.ForEach(x => pivoted.Columns.Add(new DataColumn(x, typeof(string))));
            var pivotColumns = pvtTbl.ColumnKeys.Select(cKey => cKey.DimKeys[0].ToString()).ToArray();
            pivotColumns.ForEach(colName => pivoted.Columns.Add(new DataColumn(colName, typeof(double))));
            for (int index = 0; index < pvtTbl.RowKeys.Length; index++)
            {
                DataRow dtRow = pivoted.NewRow();
                for (int i = 0; i < pvtTbl.Rows.Length; i++)
                {
                    dtRow[pvtTbl.Rows[i]] = pvtTbl.RowKeys[index].DimKeys[i];
                }
                for (int colIndex = 0; colIndex < pivotColumns.Length; colIndex++)
                {
                    dtRow[pivotColumns[colIndex]] = pvtTbl[index, colIndex].Value;
                }
                pivoted.Rows.Add(dtRow);
            }
            //var pivoted = dtSource.Pivot(
            //    fixedColumns.ToArray(),
            //    new[] { "MonthOfYear" },
            //    dr => sumDecimalDataRow(dr, "TotalAmount")
            //);
            string[] columnNames = pivoted.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
            var configColumns = writeColumns.Select(x => x.ColumnName).ToArray();
            var missingColumns = configColumns.Except(columnNames).ToArray();
            missingColumns.ForEach(cl =>
            {
                pivoted.Columns.Add(new DataColumn(cl, typeof(double)));
            });
            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 9;
                {
                    workbook.CreateSheet(writerConfig.SheetName, pivoted, writeColumns, out string logDataRange, writerConfig.HasUseColumnCaption, writerConfig.HasUseComment);
                    workbook.SaveAs(ms);
                    ms.Position = 0;
                    excelEngine.Dispose();
                }
            }
            return (fileName, ms);
        }

        private IEnumerable<ColumnViewerDto> BuildColumnsViews(ReportPeriod reportPeriod, List<XlsxReaderColumn> readerConfigColumns)
        {
            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var readerColumns = readerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = readerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var maxIndex = readerColumns.Select(x => x.ColumnIndex).Max() + 1;
            var columnHeader = (XlsxReaderColumn)renderColumn.Clone();
            columnHeader.ColumnName = "T" + periodDate.ToString("MM/yy");
            readerColumns.Add(columnHeader);
            var columnViews = _mapper.Map<List<ColumnViewerDto>>(readerColumns);
            return columnViews;
        }

        public async Task<(object ItemData, ColumnViewerDto[] ColumnViewers)> GetTemplateItemAsync<TDbContext>(Guid templateUploadId, string templateType, Type typeOfEntity, IUnitOfWork<TDbContext> unitOfWork, Guid? reportPeriodId = null) where TDbContext : BaseDbContext
        {
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(reportPeriodId);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var items = await _khtc07DetailRepository.Query(x => x.TemplateUploadId == templateUploadId).ToListAsync();
            var readerConfig = _menoryCacheManager.GetXlsxReaderConfigs().FirstOrDefault(x => x.SheetType == templateType);
            var readerColumns = BuildReaderColumns(reportPeriod, readerConfig.XlsxReaderColumns.ToList());
            var columnViews = BuildColumnsViews(reportPeriod, readerConfig.XlsxReaderColumns.ToList()).ToList();
            columnViews.Insert(0, new ColumnViewerDto()
            {
                ColumnCaption = "Id",
                ColumnName = "Id",
                DataType = "Guid",
                IsVisible = false
            });
            DataTable dtSource = new DataTable();
            using (var reader = ObjectReader.Create(items))
            {
                dtSource.Load(reader);
            }
            var props = new List<DynamicProperty>();
            columnViews.ForEach(cl =>
            {
                props.Add(new DynamicProperty()
                {
                    PropertyName = cl.ColumnName,
                    DisplayName = cl.ColumnName,
                    SystemType = getReaderNullableDataType(cl.DataType)
                });
            });
            var factory = new DynamicTypeFactory();
            var resultType = factory.CreateNewTypeWithDynamicProperties($"{templateType}Result", props);
            Type listResultType = typeof(List<>).MakeGenericType(resultType);
            return (NetJson.JsonConvert.DeserializeObject(dtSource.ToJsonString(), listResultType), columnViews.ToArray());
        }
    }
}
