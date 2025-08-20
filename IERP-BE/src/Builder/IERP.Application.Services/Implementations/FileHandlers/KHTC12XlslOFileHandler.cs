using AutoMapper;
using ClosedXML.Excel;
using Common.Extensions;
using FastMember;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SqlKata.Execution;
using System.Data;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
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
using IERP.Core.Entities.Main;
using IERP.Services.Helpers;
using NetJson = Newtonsoft.Json;

namespace IERP.Application.Services.Implementations.FileHandlers
{
    public class KHTC12XlslOFileHandler : BaseXlsIOFileHandler, IXlsIOFileHandler
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        // private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IDataPermissionService _dataPermissionService;

        private readonly ILogger<CommonXlsIOFileHandler> _logger;

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private IRepository<TemplateUpload> _templateUploadRepository => _coreUnitOfWork.GetRepository<TemplateUpload>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private IRepository<KHTC12Detail> _khtc12DetailRepository => _coreUnitOfWork.GetRepository<KHTC12Detail>();

        private IRepository<VCFCodeBPC> _vcfCodeBPCRepository => _externalUnitOfWork.GetRepository<VCFCodeBPC>();

        public KHTC12XlslOFileHandler(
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

        public async Task<DataFromFileResDto> GetDataFromXlsxFileAsync(
            IFormFile xlsxFile,
            string templateType,
            Type typeOfEntity,
            ReportPeriod? reportPeriod = null,
            Dictionary<string, string>? dicFilterParams = null)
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

            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var toPeriodDate = new DateTime(reportPeriod.Year + 3, 12, 1);
            var rangOfMonths = DateTimeHelper.MonthOfRanges(periodDate, toPeriodDate);

            var readerColumns = BuildReaderColumns(reportPeriod, readerConfig.XlsxReaderColumns.ToList());
            Dictionary<string, string> dicPropertiesMaps = readerColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            DataTable dataTable = ReadDataFromFile(xlsxFile, uploadFilePath, readerConfig.DataSheetIndex, dicPropertiesMaps);
            var importData = dataTable.DefaultView.ToTable(true, dicPropertiesMaps.Select(x => x.Value).ToArray());
            var noRenderColumns = readerColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var fixedColumns = new List<(string, Type)>();
            noRenderColumns.ForEach(x =>
            {
                fixedColumns.Add((x.MapToProperyName, getReaderDataType(x.DataType)));
            });
            var newColumns = new List<(string, Type)>()
            {
                ("Year", typeof(string)),
                ("Amount", typeof(object))
            };
            var seftData = UnpivotDataTable(importData, fixedColumns, newColumns);
            seftData.Columns.Add(new DataColumn("CFCodeId", typeof(Guid)));
            DataSet validateData = GetValidateData(_coreUnitOfWork, readerConfig);
            if (seftData.Rows.Count == 0)
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            var errors = ValidationDataHelper.ValidationData(seftData, validateData, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                var showViErrors = errors.Select(x => x.ReplaceErrorMessage(dicPropertiesMaps));
                throw new BusinessException(string.Join(Environment.NewLine, showViErrors), AppErrorCode.INVALID_DATA_FILE);
            }
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = readerConfig.XlsxReaderSetProperties.Where(x => x.XlsxReaderConfigId == readerConfig.Id).ToList();
                string[] columnNames = seftData.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
                var configColumns = setDataColumns.Select(x => x.ToProperyName).Distinct().ToList();
                var missingColumns = configColumns.Except(columnNames).ToArray();
                missingColumns.ForEach(cl =>
                {
                    seftData.Columns.Add(new DataColumn(cl));
                });
                ValidationDataHelper.SetPropertyData(seftData, validateData, setDataColumns);
            }
            var jsonData = seftData.ToJsonString(isIgnoreNull: false);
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
            var toPeriodDate = new DateTime(reportPeriod.Year + 5, 1, 1);
            var rangOfMonths = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);
            var readerColumns = readerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = readerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var maxIndex = readerColumns.Select(x => x.ColumnIndex).Max() + 1;
            rangOfMonths.ForEach(year =>
            {
                var columnHeaderCaption = year.ToString();
                var columnHeader = (XlsxReaderColumn)renderColumn.Clone();
                columnHeader.ColumnName = columnHeaderCaption;
                columnHeader.MapToProperyName = year.ToString();
                columnHeader.ColumnIndex = maxIndex++;
                readerColumns.Add(columnHeader);
            });
            return readerColumns;
        }

        private IEnumerable<XlsxWriterColumn> BuildWriterColumns(ReportPeriod reportPeriod, List<XlsxWriterColumn> writerConfigColumns)
        {
            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var toPeriodDate = new DateTime(reportPeriod.Year + 5, 1, 1);
            var rangOfMonths = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);

            var writeColumns = writerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = writerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var maxIndex = writeColumns.Select(x => x.ColumnIndex).Max() + 1;
            rangOfMonths.ForEach(mth =>
            {
                var columnHeaderCaption = mth.ToString();
                var columnHeader = (XlsxWriterColumn)renderColumn.Clone();
                columnHeader.ColumnCaption = columnHeaderCaption;
                columnHeader.ColumnName = columnHeaderCaption;
                columnHeader.ColumnIndex = maxIndex++;
                columnHeader.DataPropertyName = columnHeaderCaption;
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

            var writerColumns = BuildWriterColumns(reportPeriod, writerConfig.XlsxWriterColumns.ToList());

            var inEffect = await _templateUploadRepository.Query(x => x.ReportPeriodId == reportPeriod.Id && x.Type == TemplateUploadType.KHTC12.ToString())
                                                          .Where(x => x.Status == TemplateUploadStatus.InEffect.ToString())
                                                          .OrderByDescending(x => x.CreatedAt)
                                                          .FirstOrDefaultAsync();
            var initData = new List<KHTC12Detail>();
            var dataTable = new DataTable();
            var dataSet = new DataSet();
            if (inEffect != null)
                initData = await _khtc12DetailRepository.Query(x => x.TemplateUploadId == inEffect.Id).ToListAsync();

            if (inEffect == null || initData.Count() == 0)
            {
                dataTable = DataTableHelper.FakeDataOfSheet(writerColumns);
            }
            else
            {
                DataTable dtSource = new DataTable();
                using (var reader = ObjectReader.Create(initData))
                {
                    dtSource.Load(reader);
                }
                var fixedColumns = writerColumns.Where(x => x.IsRenderColumn == false)
                                                .OrderBy(x => x.ColumnIndex)
                                                .Select(x => x.ColumnName)
                                                .ToList();
                dataTable = dtSource.Pivot(
                    fixedColumns.ToArray(),
                    new[] { "Year" },
                    dr => sumDoubleDataRow(dr, "Amount"),
                    x => (x.ToString(), typeof(double))
                );
                string[] columnNames = dataTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
                var configColumns = writerColumns.Select(x => x.ColumnName).ToArray();
                var missingColumns = configColumns.Except(columnNames).ToArray();
                missingColumns.ForEach(cl =>
                {
                    dataTable.Columns.Add(new DataColumn(cl, typeof(double)));
                });
            }
            MemoryStream ms = new MemoryStream();
            using (var xlworkbook = new XLWorkbook())
            {
                xlworkbook.Style.Font.FontName = "Arial";
                xlworkbook.Style.Font.SetFontSize(9);

                xlworkbook.CreateSheet(writerConfig.SheetName, dataTable, dataSet, writerColumns, out string logDataRange, writerConfig.HasUseColumnCaption, writerConfig.HasUseComment);
                xlworkbook.SaveAs(ms);
                ms.Position = 0;
                xlworkbook.Dispose();
            }
            return (fileName, ms);
        }

        private IEnumerable<ColumnViewerDto> BuildColumnsViews(ReportPeriod reportPeriod, List<XlsxReaderColumn> readerConfigColumns)
        {
            var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
            var toPeriodDate = new DateTime(reportPeriod.Year + 5, 1, 1);
            var rangOfMonths = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);

            var readerColumns = readerConfigColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var renderColumn = readerConfigColumns.Where(x => x.IsRenderColumn == true).FirstOrDefault();
            var maxIndex = readerColumns.Select(x => x.ColumnIndex).Max() + 1;
            var columnViews = _mapper.Map<List<ColumnViewerDto>>(readerColumns); //  new List<ColumnViewerDto>();
            rangOfMonths.ForEach(year =>
            {
                columnViews.Add(new ColumnViewerDto()
                {
                    ColumnName = year.ToString(),
                    ColumnCaption = year.ToString(),
                    DataType = "Float",
                    NumberFormat = "###,##.0####",
                    ColumnWidth = 9,
                });
            });
            return columnViews;
        }

        public async Task<(object ItemData, ColumnViewerDto[] ColumnViewers)> GetTemplateItemAsync<TDbContext>(Guid templateUploadId, string templateType, Type typeOfEntity, IUnitOfWork<TDbContext> unitOfWork, Guid? reportPeriodId = null) where TDbContext : BaseDbContext
        {
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(reportPeriodId);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var items = await _khtc12DetailRepository.Query(x => x.TemplateUploadId == templateUploadId).ToListAsync();

            var readerConfig = _menoryCacheManager.GetXlsxReaderConfigs().FirstOrDefault(x => x.SheetType == templateType);
            var readerColumns = BuildReaderColumns(reportPeriod, readerConfig.XlsxReaderColumns.ToList());
            var columnViews = BuildColumnsViews(reportPeriod, readerConfig.XlsxReaderColumns.ToList()).ToList();
            Dictionary<string, string> dicPropertiesMaps = readerColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());

            var noRenderColumns = readerColumns.Where(x => x.IsRenderColumn == false).OrderBy(x => x.ColumnIndex).ToList();
            var fixedColumns = readerColumns.Where(x => x.IsRenderColumn == false)
                                            .OrderBy(x => x.ColumnIndex)
                                            .Select(x => x.MapToProperyName)
                                            .ToList();

            fixedColumns.Insert(0, "RowIndex");
            columnViews.Insert(0, new ColumnViewerDto()
            {
                ColumnCaption = "RowIndex",
                ColumnName = "RowIndex",
                DataType = "int",
                IsVisible = false
            });
            DataTable dtSource = new DataTable();
            using (var reader = ObjectReader.Create(items))
            {
                dtSource.Load(reader);
            }
            dtSource.Columns.Add("RowIndex");
            var output = dtSource.Pivot(
                fixedColumns.ToArray(),
                new[] { "Year" },
                dr => sumDoubleDataRow(dr, "Amount")
            );
            int rowIndex = 1;
            foreach (DataRow dr in output.Rows)
            {
                dr["RowIndex"] = rowIndex++;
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
            return (NetJson.JsonConvert.DeserializeObject(output.ToJsonString(), listResultType), columnViews.ToArray());
        }
    }
}
