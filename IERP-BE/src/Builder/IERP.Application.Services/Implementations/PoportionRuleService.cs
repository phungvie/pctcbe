using AutoMapper;
using Dapper;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.Drawing;
using Syncfusion.XlsIO;
using System.Data;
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
using IERP.Common.Helpers;
using IERP.Common.Libraries.LockProvider;
using IERP.Common.Models.Identity;
using IERP.Common.Models.Main;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;
using IERP.Services.Helpers;
using IERP.Services.Implementations;

namespace IERP.Application.Services.Implementations
{
    public class PoportionRuleService : IPoportionRuleService
    {
        // private readonly IMapper _mapper;

        // private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        // private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        // private readonly ILogger<PoportionRuleService> _logger;

        // private readonly IApiSession _currentSession;

        // private readonly IMenoryCacheManager _menoryCacheManager;

        // private readonly INotificationService _notificationService;

        // private readonly INumberingService _numberingService;

        // private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        // private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        // private IRepository<ShortAppUser> _appUserRepository => _coreUnitOfWork.GetRepository<ShortAppUser>();

        // private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        // private IRepository<FinancialPlanExportHistory> _historyRepository => _coreUnitOfWork.GetRepository<FinancialPlanExportHistory>();

        // private static ConcurrentThreadLocker<string> _lockInstance = new ConcurrentThreadLocker<string>();

        // public PoportionRuleService(
        //    IUnitOfWork<CoreDbContext> coreUnitOfWork,
        //    IUnitOfWork<ExternalDbContext> externalUnitOfWork,
        //    IMapper mapper,
        //    IApiSession currentSession,
        //    INumberingService numberingService,
        //    INotificationService notificationService,
        //    IMenoryCacheManager menoryCacheManager,
        //    ILogger<PoportionRuleService> logger)
        // {
        //     _coreUnitOfWork = coreUnitOfWork;
        //     _externalUnitOfWork = externalUnitOfWork;
        //     _currentSession = currentSession;
        //     _menoryCacheManager = menoryCacheManager;
        //     _numberingService = numberingService;
        //     _notificationService = notificationService;
        //     _mapper = mapper;
        //     _logger = logger;
        // }

        // public async Task<bool> ImportDataAsync(UploadReportRequest uploadReportRequest)
        // {
        //     _logger.LogInformation("Begin: ImportDataAsync");

        //     var templateConfig = await _templateConfigRepository.Query(x => x.Type == uploadReportRequest.Type).FirstOrDefaultAsync();
        //     if (templateConfig == null)
        //         throw new NotSupportedException($"TemplateUploadService does not support template {uploadReportRequest.Type}");

        //     ReportPeriod reportPeriod = null;
        //     if (templateConfig.IsRequiredPeriod)
        //     {
        //         if (!uploadReportRequest.PeriodId.HasValue)
        //             throw new NotSupportedException($"TemplateUploadService of template {uploadReportRequest.Type} is required reportPeriodId");

        //         reportPeriod = await _reportPeriodRepository.FindByIdAsync(uploadReportRequest.PeriodId);
        //         if (reportPeriod == null)
        //             throw new BusinessException($"Object with id = {uploadReportRequest.PeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //         if (reportPeriod.Type != templateConfig.PeriodType)
        //             throw new NotSupportedException($"TemplateUploadService does not support template {uploadReportRequest.Type} with ReportPeriod of {reportPeriod.Type}");

        //         var statusProp = typeof(ReportPeriod).GetProperty(templateConfig.PropStatusCheck);
        //         var periodStatus = statusProp?.GetValue(reportPeriod)?.ToString();
        //         if (periodStatus != PeriodStatus.Active.ToString())
        //             throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);
        //     }
        //     Enum.TryParse(uploadReportRequest.Type, out TemplateUploadType templateUploadType);
        //     var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
        //     var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
        //     var itemDetailRepository = _fileHandlerServiceFactory.GetDynamicRepository(templateUploadType, itemType, _coreUnitOfWork);
        //     var fileRes = await fileHandler.GetDataFromXlsxFileAsync(uploadReportRequest.FileDto.File, uploadReportRequest.Type, itemType, reportPeriod);
        //     var templateUpload = new TemplateUpload()
        //     {
        //         Type = uploadReportRequest.Type,
        //         Name = fileRes.FileName,
        //         FileUrl = fileRes.FilePath,
        //         Status = TemplateUploadStatus.AwaitConfirmed.ToString(),
        //         ReportPeriodId = templateConfig.IsRequiredPeriod ? uploadReportRequest.PeriodId : null,
        //         Version = "",
        //         ApproveDate = uploadReportRequest.ApproveDate
        //     };
        //     var dateNow = DateTime.UtcNow;
        //     bool isSuccess = false;
        //     string lockInstanceKey = $"GenerateNo_{templateUploadType}_{reportPeriod?.Id}";
        //     try
        //     {
        //         templateUpload.Version = await GetVersion(lockInstanceKey, uploadReportRequest.Type, reportPeriod);
        //         using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
        //         {
        //             try
        //             {
        //                 _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
        //                                             && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
        //                                             && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString())
        //                                     .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
        //                                                         .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
        //                                                         .SetProperty(x => x.ModifiedAt, x => dateNow));
        //                 await _templateUploadRepository.InsertAsync(templateUpload);
        //                 var propertyInclude = new Dictionary<string, object>()
        //                 {
        //                     { "TemplateUploadId", templateUpload.Id },
        //                 };
        //                 MethodInfo bulkInsertMethod = itemDetailRepository.GetType().GetMethod("BulkInsertAsync");
        //                 var taskInsert = (Task)bulkInsertMethod.Invoke(itemDetailRepository, new object[] { fileRes.Data, propertyInclude, true });
        //                 await taskInsert.ConfigureAwait(false);
        //                 isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
        //                 transaction.Commit();
        //             }
        //             catch (Exception e)
        //             {
        //                 transaction.Rollback();
        //                 _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
        //                 isSuccess = false;
        //             }
        //         }
        //     }
        //     finally
        //     {
        //         _lockInstance.Release(lockInstanceKey);
        //     }

        //     _logger.LogInformation("End: UploadTemplateDetailAsync");
        //     return isSuccess;
        // }

        // public async Task<IPagedResult<TemplateUploadResultDto>> FilterAsync(PagingDto pagingDto, TemplateUploadFilterDto filterDto)
        // {
        //     _logger.LogInformation("Begin: FilterAsync");
        //     var query = _templateUploadRepository.Query(x => x.Type == filterDto.Type);
        //     var queryItemInEffect = _templateUploadRepository.Query(x => x.Type == filterDto.Type);
        //     if (filterDto.ReportPeriodId.HasValue)
        //     {
        //         query = query.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
        //         queryItemInEffect = queryItemInEffect.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
        //     }
        //     if (!filterDto.SearchKey.IsNullOrWhiteSpace())
        //     {
        //         query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
        //         queryItemInEffect = queryItemInEffect.SearchByFields(filterDto.SearchKey, x => x.Name);
        //     }
        //     if (!filterDto.Status.IsNullOrWhiteSpace())
        //         query = query.Where(x => x.Status == filterDto.Status);

        //     if (filterDto.ApproveDate.HasValue)
        //     {
        //         if(!filterDto.Status.IsNullOrWhiteSpace() && filterDto.Status != TemplateUploadStatus.InEffect.ToString())
        //             query = query.Where(x => x.ApproveDate == filterDto.ApproveDate);
        //         else
        //             query = query.Where(x => x.ApproveDate >= filterDto.ApproveDate);
        //     }

        //     if (filterDto.CreatedAt.HasValue)
        //     {
        //         query = query.Where(x => x.CreatedAt.Value.Month == filterDto.CreatedAt.Value.Month && x.CreatedAt.Value.Year == filterDto.CreatedAt.Value.Year);
        //     }

        //     if (filterDto.CreatedBy.HasValue)
        //     {
        //         query = query.Where(x => x.CreatedBy == filterDto.CreatedBy);
        //     }

        //     if (filterDto.ConfirmedBy.HasValue)
        //     {
        //         query = query.Where(x => x.ConfirmedBy == filterDto.ConfirmedBy);
        //     }

        //     if (filterDto.ShoppingCenterId.HasValue)
        //     {
        //         query = query.Where(x => x.ShoppingCentreId == filterDto.ShoppingCenterId);
        //     }

        //     var strQuery = query.ToQueryString();
        //     var items = await query.OrderByDescending(x => x.CreatedAt)
        //                            .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
        //                            .Include(x => x.UserCreated)
        //                            .Include(x => x.UserConfirmed)
        //                            .Include(x => x.Period)
        //                            .ToArrayAsync();

        //     var inEffectItem = await queryItemInEffect.Where(x => x.Status == TemplateUploadStatus.InEffect.ToString())
        //                                               .Include(x => x.UserCreated)
        //                                               .Include(x => x.UserConfirmed)
        //                                               .Include(x => x.Period)
        //                                               .FirstOrDefaultAsync();
        //     var total = await query.CountAsync();
        //     var result = new PagedResult<TemplateUploadResultDto>
        //     {
        //         PageIndex = pagingDto.PageNumber,
        //         PageSize = pagingDto.PageSize,
        //         TotalCount = total,
        //         Items = _mapper.Map<TemplateUploadResultDto[]>(items),
        //         TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize),
        //         ExtraData = _mapper.Map<TemplateUploadResultDto>(inEffectItem)
        //     };
        //     _logger.LogInformation("End: FilterAsync");
        //     return result;
        // }

        // public async Task<TemplateUploadDto> GetAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: GetAsync");
        //     var templateQuery = _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType);
        //     var template = await templateQuery.Include(x => x.UserCreated)
        //                                       .Include(x => x.UserConfirmed)
        //                                       .Include(x => x.Period)
        //                                       .FirstOrDefaultAsync();

        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     var templatedto = _mapper.Map<TemplateUploadDto>(template);
        //     Enum.TryParse(template.Type, out TemplateUploadType templateUploadType);
        //     var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
        //     var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
        //     var (items, columnViewers) = await fileHandler.GetTemplateItemAsync(dto.Id, template.Type, itemType, _coreUnitOfWork, template.ReportPeriodId);
        //     templatedto.DetailData = items;
        //     templatedto.ColumnViewers = columnViewers;
        //     return templatedto;
        // }

        // private async Task<string> GetVersion(string lockInstanceKey, string templateUploadType, ReportPeriod? reportPeriod)
        // {
        //     _logger.LogInformation("Begin: GetVersion");
        //     GenerateNumberingDto configNumbering = null;
        //     await _lockInstance.WaitAsync(lockInstanceKey, CommonConstants.DefaultLockInMilliseconds);
        //     try
        //     {
        //         string periodNo = "";
        //         string numberingType = "";

        //         if (reportPeriod == null)
        //         {
        //             numberingType = templateUploadType;
        //         }
        //         if (reportPeriod != null && reportPeriod.Month == null)
        //         {
        //             periodNo = string.Format("{0}", reportPeriod.Year.ToString());
        //             numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
        //         }
        //         if (reportPeriod != null && reportPeriod.Month != null)
        //         {
        //             periodNo = string.Format("{0}.{1}", reportPeriod.Year.ToString(), reportPeriod.Month?.ToString().PadLeft(2, '0'));
        //             numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
        //         }

        //         configNumbering = await GenerateVersion(templateUploadType, numberingType, periodNo);
        //     }
        //     catch (Exception)
        //     {
        //         _lockInstance.Release(lockInstanceKey);
        //         _logger.LogError("ERROR: Cann't get version.");
        //     }
        //     _logger.LogInformation("End: GetVersion");
        //     return configNumbering.NewObjectNo;
        // }

        // public async Task<GenerateNumberingDto> GenerateVersion(string templateUploadType, string numberingType, string periodNo)
        // {
        //     _logger.LogInformation("Begin: GenerateVersion");
        //     var count = 0;
        //     var isCreated = false;
        //     var configNumbering = await _numberingRepository.Query(x => x.Type == numberingType).FirstOrDefaultAsync();

        //     if (configNumbering == null)
        //     {
        //         isCreated = true;
        //         configNumbering = new ConfigNumbering()
        //         {
        //             Type = numberingType,
        //             Prefix = periodNo.IsNullOrWhiteSpace() ? "{count}" : periodNo + ".{count}",
        //             StartNumber = "1"
        //         };
        //     }

        //     string newObjectNo = configNumbering.Prefix;
        //     var startNumber = 0;
        //     int.TryParse(configNumbering.StartNumber, out startNumber);
        //     do
        //     {
        //         newObjectNo = newObjectNo.Replace(NumberingKeyword.Count, startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0'));
        //         startNumber++;

        //         count++;
        //         if (count > CommonConstants.LimitLoop)
        //             throw new BusinessException("Can not generate no", AppErrorCode.CAN_NOT_GENERATE_NO);
        //     }
        //     while (await _templateUploadRepository.CountAsync(o => o.Type == templateUploadType && o.Version == newObjectNo) > 0);

        //     configNumbering.StartNumber = startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0');

        //     var generateNumbering = new GenerateNumberingDto();

        //     generateNumbering.NewObjectNo = newObjectNo;
        //     generateNumbering.Numbering = _mapper.Map<ConfigNumberingDto>(configNumbering);
        //     generateNumbering.Type = numberingType;

        //     if (isCreated == true)
        //         await _numberingRepository.InsertAsync(configNumbering);
        //     else
        //         await _numberingRepository.UpdateAsync(configNumbering);

        //     _logger.LogInformation("End: GenerateVersion");
        //     return generateNumbering;
        // }

        // public async Task<bool> ConfirmTemplateAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: ConfirmTemplateAsync");
        //     var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
        //         throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

        //     var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();

        //     var dateNow = DateTime.UtcNow;
        //     template.Status = TemplateUploadStatus.Confirmed.ToString();
        //     template.ConfirmedAt = dateNow;
        //     template.ConfirmedBy = _currentSession.UserId;
        //     bool isSuccess = false;
        //     using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
        //     {
        //         try
        //         {
        //             _templateUploadRepository.Query(x => x.Type == template.Type
        //                                         && x.ReportPeriodId == template.ReportPeriodId
        //                                         && x.Status == TemplateUploadStatus.Confirmed.ToString())
        //                                 .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
        //                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
        //                                                     .SetProperty(x => x.ModifiedAt, x => dateNow));

        //             await _templateUploadRepository.UpdateAsync(template);
        //             isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
        //             transaction.Commit();

        //             string notifyMsg;
        //             if (template.ReportPeriodId == null)
        //                 notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";
        //             else
        //                 notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";

        //             BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
        //             {
        //                 ModuleName = string.Format($"{template.Type}Report"),
        //                 Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
        //                                    .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
        //                                    .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
        //                                    .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
        //                 RefId = template.Id.ToString(),
        //                 RefType = template.Type
        //             }));
        //         }
        //         catch (Exception e)
        //         {
        //             transaction.Rollback();
        //             _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
        //             isSuccess = false;
        //         }
        //     }
        //     _logger.LogInformation("End: ConfirmTemplateAsync");
        //     return isSuccess;
        // }

        // public async Task<bool> CancelTemplateAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: CancelTemplateAsync");
        //     var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
        //         throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

        //     template.Status = TemplateUploadStatus.Canceled.ToString();
        //     template.ConfirmedAt = DateTime.UtcNow;
        //     template.ConfirmedBy = _currentSession.UserId;
        //     await _templateUploadRepository.UpdateAsync(template);
        //     var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;

        //     string notifyMsg;
        //     if (template.ReportPeriodId == null)
        //         notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";
        //     else
        //         notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

        //     var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
        //     BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
        //     {
        //         CreatedBy = template.CreatedBy,
        //         ModuleName = string.Format($"{template.Type}Report"),
        //         Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
        //                                    .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
        //                                    .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
        //                                    .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
        //         RefId = template.Id.ToString(),
        //         RefType = template.Type
        //     }));
        //     _logger.LogInformation("End: CancelTemplateAsync");
        //     return isSuccess;
        // }

        // public async Task<bool> ApproveTemplateAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: ApproveTemplateAsync");
        //     var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     if (template.Status != TemplateUploadStatus.Confirmed.ToString())
        //         throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

        //     var dateNow = DateTime.UtcNow;
        //     template.Status = TemplateUploadStatus.InEffect.ToString();
        //     template.ConfirmedAt = dateNow;
        //     template.ConfirmedBy = _currentSession.UserId;
        //     bool isSuccess = false;

        //     var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
        //     using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
        //     {
        //         try
        //         {
        //             _templateUploadRepository.Query(x => x.Type == template.Type
        //                                         && x.ReportPeriodId == template.ReportPeriodId
        //                                         && x.Status == TemplateUploadStatus.InEffect.ToString())
        //                                 .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
        //                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
        //                                                     .SetProperty(x => x.ModifiedAt, x => dateNow));

        //             await _templateUploadRepository.UpdateAsync(template);
        //             isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
        //             transaction.Commit();

        //             string notifyMsg;
        //             if (template.ReportPeriodId == null)
        //                 notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã phê duyệt. Bấm vào để xem chi tiết.";
        //             else
        //                 notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã phê duyệt. Bấm vào để xem chi tiết.";

        //             BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
        //             {
        //                 CreatedBy = template.CreatedBy,
        //                 ModuleName = string.Format($"{template.Type}Report"),
        //                 Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
        //                                    .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
        //                                    .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
        //                                    .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
        //                 RefId = template.Id.ToString(),
        //                 RefType = template.Type
        //             }));
        //         }
        //         catch (Exception e)
        //         {
        //             transaction.Rollback();
        //             _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
        //             isSuccess = false;
        //         }
        //     }

        //     _logger.LogInformation("End: ApproveTemplateAsync");
        //     return isSuccess;
        // }

        // public async Task<bool> RefuseTemplateAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: CancelTemplateAsync");
        //     var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     if (template.Status != TemplateUploadStatus.Confirmed.ToString())
        //         throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

        //     template.Status = TemplateUploadStatus.Canceled.ToString();
        //     template.ConfirmedAt = DateTime.UtcNow;
        //     template.ConfirmedBy = _currentSession.UserId;
        //     await _templateUploadRepository.UpdateAsync(template);
        //     var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;

        //     string notifyMsg;
        //     if (template.ReportPeriodId == null)
        //         notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";
        //     else
        //         notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

        //     var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
        //     BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
        //     {
        //         CreatedBy = template.CreatedBy,
        //         ModuleName = string.Format($"{template.Type}Report"),
        //         Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
        //                            .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
        //                            .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
        //                            .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(string.Format($"{template.Type}Report"))),
        //         RefId = template.Id.ToString(),
        //         RefType = template.Type
        //     }));
        //     _logger.LogInformation("End: CancelTemplateAsync");
        //     return isSuccess;
        // }

        // public async Task<FileDescription> DownloadTemplateAsync(string type, Dictionary<string, string> dicFilterParams)
        // {
        //     _logger.LogInformation("Begin: DownloadTemplateAsync");
        //     var templateConfig = await _templateConfigRepository.Query(x => x.Type == type).FirstOrDefaultAsync();
        //     if (templateConfig == null)
        //         throw new NotSupportedException($"TemplateUploadService does not support template {type}");

        //     ReportPeriod? reportPeriod = null;
        //     if (templateConfig.IsRequiredPeriodWhenExport == true)
        //     {
        //         dicFilterParams.TryGetValue("reportPeriodId", out string strPeriodId);
        //         var reportPeriodId = Guid.Parse(strPeriodId);
        //         if (reportPeriodId == Guid.Empty)
        //             throw new NotSupportedException($"TemplateUploadService of template {type} is required reportPeriodId");

        //         reportPeriod = await _reportPeriodRepository.FindByIdAsync(reportPeriodId);
        //         if (reportPeriod == null)
        //             throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //         if (reportPeriod.Type != templateConfig.PeriodType)
        //             throw new NotSupportedException($"TemplateUploadService does not support template {type} with ReportPeriod of {reportPeriod.Type}");

        //         var statusProp = typeof(ReportPeriod).GetProperty(templateConfig.PropStatusCheck);
        //         var periodStatus = statusProp?.GetValue(reportPeriod)?.ToString();
        //         if (periodStatus != PeriodStatus.Active.ToString())
        //             throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);
        //     }
        //     Enum.TryParse(type, out TemplateUploadType templateUploadType);
        //     var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
        //     var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
        //     var (fileName, msFileData) = await fileHandler.GetXlsxTemplateFileAsync(type, itemType, dicFilterParams, reportPeriod);
        //     _logger.LogInformation("End: DownloadTemplateAsync");
        //     return new FileDescription
        //     {
        //         ContentType = CommonConstants.XlsxContentType,
        //         Data = msFileData.ToArray(),
        //         FileName = fileName
        //     };
        // }

        // public async Task<FileDescription> ExportDataAsync(TemplateUploadReqDto dto)
        // {
        //     _logger.LogInformation("Begin: ExportDataAsync");
        //     var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
        //     if (template == null)
        //         throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

        //     var fileName = Path.Combine(_appSettings.TemplateFolderName, template.FileUrl);
        //     if (!File.Exists(fileName))
        //         throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

        //     MemoryStream ms = new MemoryStream();
        //     using (ExcelEngine excelEngine = new ExcelEngine())
        //     {
        //         IApplication application = excelEngine.Excel;
        //         FileStream inputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
        //         IWorkbook workbook = application.Workbooks.Open(inputStream, ExcelOpenType.Automatic);

        //         workbook.SaveAs(ms);
        //         ms.Position = 0;
        //         excelEngine.Dispose();
        //     }

        //     var fileResult = new FileDescription
        //     {
        //         ContentType = CommonConstants.XlsxContentType,
        //         Data = ms.ToArray(),
        //         FileName = fileName
        //     };

        //     _logger.LogInformation("End: ExportDataAsync");
        //     return fileResult;
        // }
    }
}
