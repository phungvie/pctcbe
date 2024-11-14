using AutoMapper;
using ClosedXML.Excel;
using Common.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SqlKata.Compilers;
using SqlKata.Execution;
using Syncfusion.XlsIO;
using System.Data;
using System.Text.Json;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Application.Services.Extensions;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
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
using NetJson = Newtonsoft.Json;

namespace IERP.Application.Services.Implementations.FileHandlers
{
    public class CommonXlsIOFileHandler : BaseXlsIOFileHandler, IXlsIOFileHandler
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        // private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly ILogger<CommonXlsIOFileHandler> _logger;
        private readonly IDataPermissionService _dataPermissionService;
        private IRepository<ShoppingCentre> _shoppingCenterRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public CommonXlsIOFileHandler(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IMenoryCacheManager menoryCacheManager,
            IDataPermissionService dataPermissionService,
            IApiSession currentSession,
            ILogger<CommonXlsIOFileHandler> logger,
            IMapper mapper) : base(menoryCacheManager, currentSession, logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _menoryCacheManager = menoryCacheManager;
            _mapper = mapper;
            // _currentSession = currentSession;
            _dataPermissionService = dataPermissionService;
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
            Dictionary<string, string> dicPropertiesMaps = readerConfig.XlsxReaderColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            var stream = xlsxFile.OpenReadStream();
            var filePath = Path.Combine($"{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);
            DataTable dataTable = ReadDataFromFile(xlsxFile, uploadFilePath, readerConfig.DataSheetIndex, dicPropertiesMaps);
            DataSet validateData = GetValidateData(_coreUnitOfWork, readerConfig, dicFilterParams);
            if (dataTable.Rows.Count == 0)
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);

            var errors = ValidationDataHelper.ValidationData(dataTable, validateData, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                var showViErrors = errors.Select(x => x.ReplaceErrorMessage(dicPropertiesMaps));
                throw new BusinessException(string.Join(Environment.NewLine, showViErrors), AppErrorCode.INVALID_DATA_FILE);
            }
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = readerConfig.XlsxReaderSetProperties.Where(x => x.XlsxReaderConfigId == readerConfig.Id).ToList();
                string[] columnNames = dataTable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToArray();
                var configColumns = setDataColumns.Select(x => x.ToProperyName).Distinct().ToList();
                var missingColumns = configColumns.Except(columnNames).ToArray();

                if(setDataColumns.Any(m => m.ToProperyName == "ShoppingCenterNo"))
                {
                    dataTable.Columns.Add(new DataColumn("ShoppingCenterId", typeof(Guid)));
                    var shoppingCenterIds = await _dataPermissionService.GetShoppingCentrePermissionAsync($"{templateType}Report");
                    var shoppingCenters = await _shoppingCenterRepository.Query(x => shoppingCenterIds.Contains(x.Id)).Select(x => new { x.Id, x.Name, x.No }).ToListAsync();
                    var dataShopFromFiles = (from row in dataTable.AsEnumerable()
                                            select new
                                            {
                                                ShoppingCenterNo = row.Field<string>("ShoppingCenterNo"),
                                                ShoppingCenterName = row.Field<string>("ShoppingCenterName")
                                            }).Distinct().ToList();
                    var notPers = dataShopFromFiles.ExceptBy(shoppingCenters.Select(x => x.No), sp => sp.ShoppingCenterNo).ToList();
                    if (notPers.Any())
                    {
                        var errorStrs = notPers.Select(x => $"{{Mã TTTM = {x.ShoppingCenterNo};Tên TTTM = {x.ShoppingCenterName}}}").ToArray();
                        throw new BusinessException(string.Format("Không được phép tạo dữ liệu cho {0}.", string.Join(";", errorStrs)), AppErrorCode.INVALID_DATA_FILE);
                    }
                }

                missingColumns.ForEach(cl =>
                {
                    dataTable.Columns.Add(new DataColumn(cl));
                });
                ValidationDataHelper.SetPropertyData(dataTable, validateData, setDataColumns);
            }
            var jsonData = dataTable.ToJsonString(isIgnoreNull: false);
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

        public async Task<(string fileName, MemoryStream file)> GetXlsxTemplateFileAsync(
            string templateType,
            Type typeOfEntity,
            Dictionary<string, string>? dicFilterParams = null,
            ReportPeriod? reportPeriod = null)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == templateType);
            string fileName = writerConfig.FileName;
            if (fileName.IsNullOrWhiteSpace())
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            //MemoryStream ms = new MemoryStream();
            //using (ExcelEngine excelEngine = new ExcelEngine())
            //{
            //    IApplication application = excelEngine.Excel;
            //    application.DefaultVersion = ExcelVersion.Xlsx;
            //    IWorkbook workbook = application.Workbooks.Create(0);
            //    workbook.StandardFont = "Arial";
            //    workbook.StandardFontSize = 9;
            //    {
            //        DataTable dataTable = new DataTable();
            //        if (writerConfig.HasDataInitialization)
            //            dataTable = InitDataOfSheet(_coreUnitOfWork, writerConfig.Id, XlsxConfigType.Writer, writerConfig.StoredProcedureName, dicFilterParams);

            //        if (dataTable.Rows.Count == 0)
            //            dataTable = DataTableHelper.FakeDataOfSheet(writerConfig.XlsxWriterColumns);

            //        workbook.CreateSheet(writerConfig.SheetName, dataTable, writerConfig.XlsxWriterColumns, out string logDataRange, writerConfig.HasUseColumnCaption, writerConfig.HasUseComment);
            //        workbook.SaveAs(ms);
            //        ms.Position = 0;
            //        excelEngine.Dispose();
            //    }
            //}
            MemoryStream ms = new MemoryStream();
            using (var xlworkbook = new XLWorkbook())
            {
                xlworkbook.Style.Font.FontName = "Arial";
                xlworkbook.Style.Font.SetFontSize(9);
                DataTable dataTable;
                DataSet dataSet;
                if (writerConfig.HasDataInitialization)
                    dataTable = InitDataOfSheet(_coreUnitOfWork, writerConfig.Id, XlsxConfigType.Writer, writerConfig.StoredProcedureName, dicFilterParams, out dataSet);
                else
                {
                    dataTable = DataTableHelper.FakeDataOfSheet(writerConfig.XlsxWriterColumns);
                    dataSet = new DataSet();
                }
                    
                xlworkbook.CreateSheet(writerConfig.SheetName, dataTable, dataSet, writerConfig.XlsxWriterColumns, out string logDataRange, writerConfig.HasUseColumnCaption, writerConfig.HasUseComment);
                xlworkbook.SaveAs(ms);
                ms.Position = 0;
                xlworkbook.Dispose();
            }
            return (fileName, ms);
        }

        public async Task<(object ItemData, ColumnViewerDto[] ColumnViewers)> GetTemplateItemAsync<TDbContext>(
            Guid templateUploadId,
            string templateType,
            Type typeOfEntity,
            IUnitOfWork<TDbContext> unitOfWork,
            Guid? reportPeriodId = null) where TDbContext : BaseDbContext
        {
            var tableName = typeOfEntity.GetTableName();
            var selectProps = typeOfEntity.GetSelectProps();
            var compiler = new SqlServerCompiler();
            var db = new QueryFactory(unitOfWork.Connection, compiler);
            var query = db.Query(tableName).Select(selectProps).Where("IsDeleted", false).Where("TemplateUploadId", templateUploadId);
#if DEBUG
            var sql = compiler.Compile(query).Sql;
            _logger.LogInformation(sql);
#endif

            var results = compiler.Compile(query).Query.Get();
            Type targetType = typeof(List<>).MakeGenericType(typeOfEntity);
            var json = JsonSerializer.Serialize(results);
            return (JsonSerializer.Deserialize(json, targetType), null);
        }
    }
}
