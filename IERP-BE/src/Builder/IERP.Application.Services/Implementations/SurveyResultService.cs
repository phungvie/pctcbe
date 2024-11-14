using AutoMapper;
using Common.Extensions;
using Dapper;
using Hangfire;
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
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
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
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;
using IERP.Services.Helpers;

namespace IERP.Services.Implementations
{
    public class SurveyResultService : ISurveyResultService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly INumberingService _numberingService;

        private readonly INotificationService _notificationService;

        private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly ILogger<TemplateUploadService> _logger;

        private IRepository<TemplateUpload> _templateUploadRepository => _coreUnitOfWork.GetRepository<TemplateUpload>();

        private IRepository<DCDV03Detail> _detailRepository => _coreUnitOfWork.GetRepository<DCDV03Detail>();

        private IRepository<DCDV03DetailQuestion> _detailQuestionRepository => _coreUnitOfWork.GetRepository<DCDV03DetailQuestion>();

        private IRepository<XlsxWriterConfig> _xlsxWriterConfigRepository => _coreUnitOfWork.GetRepository<XlsxWriterConfig>();

        private IRepository<XlsxWriterSPParam> _xlsxWriterSPParamRepository => _coreUnitOfWork.GetRepository<XlsxWriterSPParam>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<XlsxReaderConfig> _xlsxReaderConfigRepository => _coreUnitOfWork.GetRepository<XlsxReaderConfig>();

        private IRepository<XlsxReaderSetProperty> _readerSetPropertyRepository => _coreUnitOfWork.GetRepository<XlsxReaderSetProperty>();

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        private IRepository<Question> _questionRepository => _coreUnitOfWork.GetRepository<Question>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public SurveyResultService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            INumberingService numberingService,
            INotificationService notificationService,
            IMenoryCacheManager menoryCacheManager,
            IMapper mapper,
            IApiSession currentSession,
            ILogger<TemplateUploadService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _numberingService = numberingService;
            _notificationService = notificationService;
            _menoryCacheManager = menoryCacheManager;
            _mapper = mapper;
            _currentSession = currentSession;
            _logger = logger;
        }

        public async Task<IPagedResult<TemplateUploadResultDto>> FilterAsync(PagingDto pagingDto, TemplateUploadFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _templateUploadRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString()
                                                    && (filterDto.ReportPeriodId == null || x.ReportPeriodId == filterDto.ReportPeriodId)
                                                    && (filterDto.Status == null || x.Status == filterDto.Status))
                                                 .SearchByFields(filterDto.SearchKey, o => o.Name)
                                                 .OrderByDescending(o => o.CreatedAt);

            var items = await query.PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                   .Include(x => x.UserCreated)
                                   .Include(x => x.UserConfirmed)
                                   .Include(x => x.Period)
                                   .ToArrayAsync();

            var inEffectItem = await _templateUploadRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString()
                                                                        && x.ReportPeriodId == filterDto.ReportPeriodId
                                                                        && x.Status == TemplateUploadStatus.InEffect.ToString())
                                                 .SearchByFields(filterDto.SearchKey, o => o.Name).Include(x => x.UserCreated)
                                                 .Include(x => x.UserConfirmed)
                                                 .Include(x => x.Period)
                                                 .FirstOrDefaultAsync();

            var total = await query.CountAsync();
            var result = new PagedResult<TemplateUploadResultDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<TemplateUploadResultDto[]>(items),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize),
                ExtraData = _mapper.Map<TemplateUploadResultDto>(inEffectItem)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<TemplateUploadDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var templateQuery = _templateUploadRepository.Query(x => x.Id == id);
            var template = await templateQuery.Include(x => x.UserCreated)
                                              .Include(x => x.UserConfirmed)
                                              .Include(x => x.Period)
                                              .FirstOrDefaultAsync();

            if (template == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var templatedto = _mapper.Map<TemplateUploadDto>(template);
            _logger.LogInformation("End: GetAsync");
            return templatedto;
        }

        public async Task<IPagedResult<DCDV03DetailDto>> GetDetailAsync(PagingDto pagingDto, Guid id)
        {
            _logger.LogInformation("Begin: GetDetailAsync");

            var query = _detailRepository.Query(x => x.TemplateUpload.Type == TemplateUploadType.DCDV03.ToString()
                                                  && x.TemplateUpload.Id == id)
                                         .OrderBy(x => x.SortOrder);

            var items = await query.PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                   .Include(x => x.DetailQuestions.OrderBy(x => x.SortOrder))
                                   .AsSplitQuery()
                                   .ToArrayAsync();

            var total = await query.CountAsync();
            var result = new PagedResult<DCDV03DetailDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<DCDV03DetailDto[]>(items),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize),
            };
            _logger.LogInformation("End: GetDetailAsync");
            return result;
        }

        public async Task<bool> ApproveTemplateAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ApproveTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var dateNow = DateTime.UtcNow;
            template.Status = TemplateUploadStatus.InEffect.ToString();
            template.ConfirmedAt = dateNow;
            template.ConfirmedBy = _currentSession.UserId;
            bool isSuccess = false;
            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _templateUploadRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString()
                                                && x.ReportPeriodId == template.ReportPeriodId
                                                && x.Status == TemplateUploadStatus.InEffect.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    await _templateUploadRepository.UpdateAsync(template);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();

                    string notifyMsg;
                    if (template.ReportPeriodId == null)
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã phê duyệt. Bấm vào để xem chi tiết.";
                    else
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã phê duyệt. Bấm vào để xem chi tiết.";

                    BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
                    {
                        CreatedBy = template.CreatedBy,
                        ModuleName = string.Format($"{template.Type}Report"),
                        Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
                        RefId = template.Id.ToString(),
                        RefType = template.Type
                    }));
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }

            _logger.LogInformation("End: ApproveTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> CancelTemplateAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: CancelTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = TemplateUploadStatus.Canceled.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _templateUploadRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;

            string notifyMsg;
            if (template.ReportPeriodId == null)
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";
            else
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format($"{template.Type}Report"),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
                RefId = template.Id.ToString(),
                RefType = template.Type
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> ConfirmTemplateAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var dateNow = DateTime.UtcNow;
            template.Status = TemplateUploadStatus.Confirmed.ToString();
            template.ConfirmedAt = dateNow;
            template.ConfirmedBy = _currentSession.UserId;
            bool isSuccess = false;
            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _templateUploadRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString()
                                                && x.ReportPeriodId == template.ReportPeriodId
                                                && x.Status == TemplateUploadStatus.Confirmed.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                             .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                             .SetProperty(x => x.ModifiedAt, x => dateNow));

                    await _templateUploadRepository.UpdateAsync(template);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();

                    string notifyMsg;
                    if (template.ReportPeriodId == null)
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";
                    else
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";

                    BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
                    {
                        ModuleName = string.Format($"{template.Type}Report"),
                        Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
                        RefId = template.Id.ToString(),
                        RefType = template.Type
                    }));
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            _logger.LogInformation("End: ConfirmTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> RefuseTemplateAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: CancelTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = TemplateUploadStatus.Canceled.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _templateUploadRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;

            string notifyMsg;
            if (template.ReportPeriodId == null)
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";
            else
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format($"{template.Type}Report"),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
                RefId = template.Id.ToString(),
                RefType = template.Type
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<FileDescription> DownloadTemplateAsync()
        {
            _logger.LogInformation("Begin: DownloadTemplateAsync");
            var sheetConfigs = await _xlsxWriterConfigRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString())
                                                                .Include(x => x.XlsxWriterColumns)
                                                                .OrderBy(x => x.SheetIndex)
                                                                .ToListAsync();

            string fileName = sheetConfigs.Where(x => !x.FileName.IsNullOrWhiteSpace()).Select(x => x.FileName).FirstOrDefault();
            if (fileName.IsNullOrWhiteSpace())
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 9;
                sheetConfigs.ForEach(cfg =>
                {
                    DataSet dataset = new DataSet();
                    if (cfg.HasDataInitialization)
                        dataset = InitDataOfSheet(cfg.Id, XlsxConfigType.Writer, cfg.StoredProcedureName);
                    else
                    {
                        var dt = DataTableHelper.FakeDataOfSheet(cfg.XlsxWriterColumns);
                        dataset.Tables.Add(dt);
                    }
                    CreateSheet(workbook, cfg.SheetName, dataset.Tables[0], cfg.XlsxWriterColumns.ToList(), out string logDataRange, cfg.HasUseColumnCaption, cfg.HasUseComment);
                });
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

        public void CreateSheet(IWorkbook workbook, string sheetName, DataTable dataTable, IList<XlsxWriterColumn> columnMaps, out string dataRange, bool isUsingCaption = true, bool hasComment = false)
        {
            var sheet = workbook.Worksheets.Create(sheetName.ToUpper());
            sheet.EnableSheetCalculations();
            int totalRow = dataTable.Rows.Count;
            var rowIndex = 2;

            Dictionary<string, int> columnCells;
            var questions = _questionRepository.Query(x => x.IsActive == true).OrderBy(x => x.SortOrder).ToList();

            var index = 0;
            var columnIndex = columnMaps.Max(x => x.ColumnIndex);
            foreach (var question in questions)
            {
                sheet.Range[1, 4 + index].Value2 = question.SortOrder;
                sheet.Range[2, 4 + index].Value = question.Heading;
                sheet.Range[2, 4 + index].WrapText = true;
                sheet.Range[2, 4 + index].ColumnWidth = 50;
                sheet.Range[2, 4 + index].AutofitRows();
                sheet.Range[2, 4 + index].AutofitColumns();
                sheet.Range[2, 4 + index].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range[1, 4 + index].CreateHeaderStyle();
                sheet.Range[2, 4 + index].CreateHeaderStyle();
                columnMaps.Add(new XlsxWriterColumn()
                {
                    Id = Guid.NewGuid(),
                    ColumnCaption = " ",
                    ColumnName = question.SortOrder.ToString(),
                    ColumnIndex = columnIndex,
                    ColumnDataType = "Numeric",
                    NumberFormat = "##,###"
                });
                index++;
                columnIndex++;
            }

            sheet.CreateHeaderRow(columnMaps, rowIndex, out columnCells, isUsingCaption, hasComment);

            index = 0;
            foreach (var question in questions)
            {
                sheet.Range[1, 4 + index].Value2 = question.SortOrder;
                sheet.Range[2, 4 + index].Value = question.Heading;
                sheet.Range[2, 4 + index].WrapText = true;
                sheet.Range[2, 4 + index].ColumnWidth = 50;
                sheet.Range[2, 4 + index].AutofitRows();
                sheet.Range[2, 4 + index].AutofitColumns();
                sheet.Range[2, 4 + index].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                sheet.Range[1, 4 + index].CreateHeaderStyle();
                sheet.Range[2, 4 + index].CreateHeaderStyle();
                index++;
            }
            var beginDataRow = rowIndex + 1;
            //sheet.CreateName(columnMaps, columnCells, rowIndex + 1, totalRow + rowIndex);
            //var autoSizeColumns = columnMaps.Where(o => o.IsAutoSizeColumn == true).Select(o => o.ColumnName).ToList();
            //var columnForInitData = columnMaps.Where(c => c.HasDataInitialization == true).ToList();
            if (columnMaps.Any())
            {
                foreach (DataRow dr in dataTable.Rows)
                {
                    sheet.CreateDataRow(dr, columnCells, columnMaps, beginDataRow, ref rowIndex);
                }
            }
            var maxColumn = columnMaps.Count();
            dataRange = "";//sheet.Range[2, 1, rowIndex, columnCells.Count()].Address.ToString();
        }

        public async Task<FileDescription> ExportDataAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ExportDataAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var fileName = Path.Combine(_appSettings.TemplateFolderName, template.FileUrl);
            if (!File.Exists(fileName))
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                FileStream inputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                IWorkbook workbook = application.Workbooks.Open(inputStream, ExcelOpenType.Automatic);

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

            _logger.LogInformation("End: ExportDataAsync");
            return fileResult;
        }

        public async Task<bool> ImportDataAsync(UploadReportRequest uploadReportRequest)
        {
            _logger.LogInformation("Begin: ImportDataAsync");
            ReportPeriod? reportPeriod = null;
            if (uploadReportRequest.PeriodId != null)
            {
                reportPeriod = await _reportPeriodRepository.FindByIdAsync(uploadReportRequest.PeriodId);
                if (reportPeriod == null)
                    throw new BusinessException($"Object with id = {uploadReportRequest.PeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                if (reportPeriod.Status != PeriodStatus.Active.ToString())
                    throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);
            }

            ExcelHelper.ValidateXlsxFile(uploadReportRequest.FileDto.File);

            bool isSuccess = await UploadTemplateDetailAsync(uploadReportRequest, reportPeriod);

            _logger.LogInformation("End: ImportDataAsync");
            return true;
        }

        public async Task<bool> UploadTemplateDetailAsync(UploadReportRequest uploadReportRequest, ReportPeriod? reportPeriod)
        {
            _logger.LogInformation("Begin: UploadTemplateDetailAsync");
            var templateDetailRepository = _coreUnitOfWork.GetRepository<DCDV03Detail>();
            var readerConfig = await _xlsxReaderConfigRepository.Query(x => x.SheetType == TemplateUploadType.DCDV03.ToString())
                                                                .Include(x => x.XlsxReaderColumns.OrderBy(c => c.ColumnIndex))
                                                                .FirstOrDefaultAsync();

            var writerConfig = await _xlsxWriterConfigRepository.Query(x => x.Type == TemplateUploadType.DCDV03.ToString())
                                                                .OrderBy(x => x.SheetIndex)
                                                                .ToListAsync();

            var questions = await _questionRepository.Query().ToListAsync();

            string fileName = writerConfig.Where(x => !x.FileName.IsNullOrWhiteSpace()).Select(x => x.FileName).FirstOrDefault();

            if (readerConfig == null)
                throw new BusinessException($"Cannot find config xlsx reader of template {TemplateUploadType.DCDV03.ToString()}", AppErrorCode.CAN_NOT_FIND_XLSX_CONFIG);

            var templateUpload = new TemplateUpload()
            {
                Type = TemplateUploadType.DCDV03.ToString(),
                Name = uploadReportRequest.FileDto.File.FileName,
                Status = TemplateUploadStatus.AwaitConfirmed.ToString(),
                ReportPeriodId = uploadReportRequest.PeriodId,
                Version = "",
                FileUrl = ""
            };

            Dictionary<string, string> dicPropertiesMaps = readerConfig.XlsxReaderColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            var configColumnConter = dicPropertiesMaps.Count();
            var stream = uploadReportRequest.FileDto.File.OpenReadStream();
            var filePath = Path.Combine($"{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);

            var templateDetails = new List<DCDV03Detail>();
            var templateDetailQuestions = new List<DCDV03DetailQuestion>();

            var replateColumnConter = 0;
            try
            {
                using (var fileStream = new FileStream(uploadFilePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    await uploadReportRequest.FileDto.File.CopyToAsync(fileStream);
                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication application = excelEngine.Excel;
                        fileStream.Position = 0;
                        IWorkbook workbook = application.Workbooks.Open(fileStream, ExcelOpenType.Automatic, ExcelParseOptions.Default);
                        var worksheet = workbook.Worksheets[readerConfig.DataSheetIndex];
                        worksheet.UsedRangeIncludesFormatting = false;
                        worksheet.EnableSheetCalculations();
                        worksheet.ExportDataTableEvent += (ExportDataTableEventArgs e) =>
                        {
                            if (e.CellRange.HasDateTime)
                            {
                                e.DataTableValue = e.CellRange.DateTime.ToString("dd/MM/yyyy");
                            }
                        };
                        var dataRange = worksheet.Range[2, 1, worksheet.UsedRange.LastRow, 3];
                        var dataTable = worksheet.ExportDataTable(dataRange, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues | ExcelExportDataTableOptions.ColumnNames);
                        var questionInData = worksheet.Range[1, 4, 2, worksheet.UsedRange.LastColumn];

                        var isError = false;
                        var questionInSheets = new Dictionary<int, Question>();
                        foreach (var questionColumn in questionInData.Columns)
                        {
                            var questionNo = questionColumn.Rows[0].Value;
                            var questionName = questionColumn.Rows[1].Value;
                            var question = questions.FirstOrDefault(x => x.SortOrder == Int32.Parse(questionNo) && x.Heading == questionName);
                            if (question == null)
                                throw new BusinessException(string.Format("Không tồn tại {0} trong dữ liệu nguồn.", questionColumn.Rows[1].Value), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);

                            questionInSheets.Add(questionColumn.Column, question);
                        }
                        //var dataTable2 = worksheet.ExportDataTable(questionInData, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues);
                        foreach (DataColumn col in dataTable.Columns)
                        {
                            var strColumnName = col.ColumnName.Trim();
                            if (dicPropertiesMaps.ContainsKey(strColumnName))
                            {
                                col.ColumnName = dicPropertiesMaps.GetValueOrDefault(strColumnName);
                                replateColumnConter++;
                            }
                        }
                        if (replateColumnConter != configColumnConter)
                            throw new BusinessException(string.Format("Không đúng cấu trúc file mẫu {0}.", fileName), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);

                        var jsonData = dataTable.ToJsonString(isIgnoreNull: false);
                        templateDetails = jsonData.DeserializeObject<List<DCDV03Detail>>();

                        int index = 1;
                        foreach (var item in templateDetails)
                        {
                            item.Id = Guid.NewGuid();
                            var index2 = 1;
                            foreach (var question in questionInSheets)
                            {
                                var valueQuestion = worksheet.Range[index + 2, question.Key].Value;
                                if (!RegexHelper.IsMatchPattern(valueQuestion, RegexConstants.QuestionPoint))
                                    throw new BusinessException($"Số điểm [{question.Value.Heading}] phải nằm từ 0 đến 20.", AppErrorCode.INVALID_DATA_FILE);

                                templateDetailQuestions.Add(new DCDV03DetailQuestion()
                                {
                                    QuestionId = question.Value.Id,
                                    QsGroup = question.Value.QsGroup,
                                    Heading = question.Value.Heading,
                                    Value = valueQuestion.IsNullOrWhiteSpace() ? null : double.Parse(valueQuestion),
                                    QuestionSortOrder = question.Value.SortOrder,
                                    SortOrder = index2,
                                    DCDV03DetailId = item.Id
                                });
                                index2++;
                            }
                            item.SortOrder = index;
                            index++;
                        }
                        fileStream.Dispose();
                        excelEngine.Dispose();
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Error at: {nameof(UploadTemplateDetailAsync)}, Detail: {e}");
                throw new BusinessException(e.Message.ReplaceErrorMessage(dicPropertiesMaps), AppErrorCode.INVALID_DATA_FILE);
            }
            var validateData = new DataSet();
            if (readerConfig.HasCheckDataIsValid || readerConfig.HasSetPropertyValue)
            {
                validateData = InitDataOfSheet(readerConfig.Id, XlsxConfigType.Reader, readerConfig.StoredProcedureName);
            }
            var errors = ValidationDataHelper.ValidationData(templateDetails, validateData, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                throw new BusinessException(string.Join(Environment.NewLine, errors), AppErrorCode.INVALID_DATA_FILE);
            }
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = await _readerSetPropertyRepository.Query(x => x.XlsxReaderConfigId == readerConfig.Id).ToListAsync();
                ValidationDataHelper.SetPropertyData(templateDetails, validateData, setDataColumns);
            }
            if (!templateDetails.Any())
            {
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            }

            templateUpload.Version = await GetVersion(uploadReportRequest.Type, reportPeriod);
            templateUpload.FileUrl = filePath;
            var dateNow = DateTime.UtcNow;
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
                                                && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                    await _templateUploadRepository.InsertAsync(templateUpload);
                    await templateDetailRepository.BulkInsertAsync(
                        templateDetails,
                        propertiesToUpdate: new Dictionary<string, object>()
                        {
                            { "TemplateUploadId", templateUpload.Id },
                        }
                    );
                    await _detailQuestionRepository.BulkInsertAsync(templateDetailQuestions);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            //string notifyMsg;
            //if (templateUpload.ReportPeriodId == null)
            //    notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";
            //else
            //    notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";
            //BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            //{
            //    ModuleName = string.Format($"{templateUpload.Type}Report"),
            //    Message = notifyMsg.Replace(TemplateUploadParamName.Version, templateUpload.Version)
            //                               .Replace(TemplateUploadParamName.Date, templateUpload.CreatedAt.ToString("dd/MM/yyyy"))
            //                               .Replace(TemplateUploadParamName.PeriodName, reportPeriod == null ? "" : reportPeriod.Name)
            //                               .Replace(TemplateUploadParamName.ModuleName, _cachingService.GetFeatureDescription(string.Format($"{templateUpload.Type}Report"))),
            //    RefId = templateUpload.Id.ToString(),
            //    RefType = templateUpload.Type
            //}));
            _logger.LogInformation("End: UploadTemplateDetailAsync");
            return isSuccess;

        }

        private async Task<string> GetVersion(string templateUploadType, ReportPeriod? reportPeriod)
        {
            _logger.LogInformation("Begin: GetVersion");
            string periodNo = "";
            string numberingType = "";

            if (reportPeriod == null)
            {
                numberingType = templateUploadType;
            }
            if (reportPeriod != null && reportPeriod.Month == null)
            {
                periodNo = string.Format("{0}", reportPeriod.Year.ToString());
                numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
            }
            if (reportPeriod != null && reportPeriod.Month != null)
            {
                periodNo = string.Format("{0}.{1}", reportPeriod.Year.ToString(), reportPeriod.Month?.ToString().PadLeft(2, '0'));
                numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
            }

            var configNumbering = await GenerateVersion(templateUploadType, numberingType, periodNo);

            _logger.LogInformation("End: GetVersion");
            return configNumbering.NewObjectNo;
        }

        public async Task<GenerateNumberingDto> GenerateVersion(string templateUploadType, string numberingType, string periodNo)
        {
            _logger.LogInformation("Begin: GenerateVersion");
            var count = 0;
            var isCreated = false;
            var configNumbering = await _numberingRepository.Query(x => x.Type == numberingType).FirstOrDefaultAsync();

            if (configNumbering == null)
            {
                isCreated = true;
                configNumbering = new ConfigNumbering()
                {
                    Type = numberingType,
                    Prefix = periodNo.IsNullOrWhiteSpace() ? "{count}" : periodNo + ".{count}",
                    StartNumber = "1"
                };
            }

            string newObjectNo = configNumbering.Prefix;
            var startNumber = 0;
            int.TryParse(configNumbering.StartNumber, out startNumber);
            do
            {
                newObjectNo = newObjectNo.Replace(NumberingKeyword.Count, startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0'));
                startNumber++;

                count++;
                if (count > CommonConstants.LimitLoop)
                    throw new BusinessException("Can not generate no", AppErrorCode.CAN_NOT_GENERATE_NO);
            }
            while (await _templateUploadRepository.CountAsync(o => o.Type == templateUploadType && o.Version == newObjectNo) > 0);

            configNumbering.StartNumber = startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0');

            var generateNumbering = new GenerateNumberingDto();

            generateNumbering.NewObjectNo = newObjectNo;
            generateNumbering.Numbering = _mapper.Map<ConfigNumberingDto>(configNumbering);
            generateNumbering.Type = numberingType;

            if (isCreated == true)
                await _numberingRepository.InsertAsync(configNumbering);
            else
                await _numberingRepository.UpdateAsync(configNumbering);

            _logger.LogInformation("End: GenerateVersion");
            return generateNumbering;
        }

        private DataSet InitDataOfSheet(Guid configId, string configType, string storedProcedureName)
        {
            if (storedProcedureName.IsNullOrWhiteSpace())
                return new DataSet();

            var configParams = _xlsxWriterSPParamRepository.Query(c => c.Id == configId)
                                                           .OrderBy(c => c.SortOrder)
                                                           .ToList();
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
                DataTable dt = new DataTable();
                dt.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dt.Load(results);
                ds.Tables.Add(dt);
                readIndex++;
            } while (!results.IsClosed);
            return ds;
        }
    }
}
