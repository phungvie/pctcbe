using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Libraries.LockProvider;
using IERP.Common.Models.Common;
using IERP.Common.Runtime.Session;
using IERP.Common.Runtime;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;
using IERP.Services.Implementations;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Syncfusion.XlsIO;
using System.Reflection;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Common.Models.Main;
using IERP.Common.EntityInterface;
using DocumentFormat.OpenXml.Bibliography;

namespace IERP.Application.Services.Implementations
{
    public class CashOutflowService : ICashOutflowService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly INumberingService _numberingService;

        private readonly INotificationService _notificationService;

        private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IFileHandlerServiceFactory _fileHandlerServiceFactory;

        private readonly IDataPermissionService _dataPermissionService;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly ILogger<CashOutflowService> _logger;

        private IRepository<TemplateConfig> _templateConfigRepository => _coreUnitOfWork.GetRepository<TemplateConfig>();

        private IRepository<KHTC07CashOutflow> _cashOutflowRepository => _coreUnitOfWork.GetRepository<KHTC07CashOutflow>();

        private IRepository<TemplateUpload> _templateUploadRepository => _coreUnitOfWork.GetRepository<TemplateUpload>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private static ConcurrentThreadLocker<string> _lockInstance = new ConcurrentThreadLocker<string>();

        public CashOutflowService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            INumberingService numberingService,
            INotificationService notificationService,
            IMenoryCacheManager menoryCacheManager,
            IServiceScopeFactory serviceScopeFactory,
            IFileHandlerServiceFactory fileHandlerServiceFactory,
            IDataPermissionService dataPermissionService,
            IMapper mapper,
            IApiSession currentSession,
            ILogger<CashOutflowService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _numberingService = numberingService;
            _notificationService = notificationService;
            _menoryCacheManager = menoryCacheManager;
            _fileHandlerServiceFactory = fileHandlerServiceFactory;
            _dataPermissionService = dataPermissionService;
            _serviceScopeFactory = serviceScopeFactory;
            _mapper = mapper;
            _currentSession = currentSession;
            _logger = logger;
        }

        public async Task<bool> ImportDataAsync(UploadCashOutflowRequest uploadReportRequest)
        {
            _logger.LogInformation("Begin: ImportDataAsync");
            if (!uploadReportRequest.PeriodId.HasValue)
                throw new NotSupportedException($"TemplateUploadService of template {TemplateUploadType.KHTC07} is required reportPeriodId");

            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(uploadReportRequest.PeriodId);
            if (reportPeriod == null)
                throw new BusinessException($"ReportPeriod with id = {uploadReportRequest.PeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reportPeriod.Type != PeriodType.Month.ToString())
                throw new NotSupportedException($"TemplateUploadService does not support template {uploadReportRequest.Type} with ReportPeriod of {reportPeriod.Type}");

            if (reportPeriod.FinancialPlanStatus != PeriodStatus.Active.ToString())
                throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);

            var shopingCenter = await _shoppingCentreRepository.Query(x => x.Id == uploadReportRequest.ShoppingCentreId).FirstOrDefaultAsync();
            if (shopingCenter == null)
                throw new BusinessException($"ShopingCenter Object with id = {uploadReportRequest.ShoppingCentreId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var queryUserId = uploadReportRequest.AssignedTo.HasValue ? uploadReportRequest.AssignedTo : _currentSession.UserId;
            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionByUserAsync(FeatureName.CashOutflow, queryUserId);
            if (!shoppingCentreIds.Contains(shopingCenter.Id))
                throw new BusinessException("Invalid permission in currently selected shopping centre.", AppErrorCode.SHOPPING_CENTRE_INVALID_PERMISSION);

            var fileHandler = _fileHandlerServiceFactory.GetService(TemplateUploadType.KHTC07);
            var itemType = _fileHandlerServiceFactory.GetFileItemType(TemplateUploadType.KHTC07);
            var itemDetailRepository = _fileHandlerServiceFactory.GetDynamicRepository(TemplateUploadType.KHTC07, itemType, _coreUnitOfWork);
            var fileRes = await fileHandler.GetDataFromXlsxFileAsync(uploadReportRequest.FileDto.File, TemplateUploadType.KHTC07.ToString(), typeof(KHTC07CashOutflow), reportPeriod);
            var fileDataDetails = (List<KHTC07CashOutflow>)fileRes.Data;
            var hasMoreShopingCenter = fileDataDetails.Where(x => x.ShoppingCentreId != shopingCenter.Id).Any();
            if (hasMoreShopingCenter)
                throw new BusinessException($"The file has ShoppingCenter Data that does not match the selected content {shopingCenter.Id}!", AppErrorCode.INVALID_TTTM_DATA_IN_FILE);

            var templateUpload = new TemplateUpload()
            {
                Type = uploadReportRequest.Type,
                Name = fileRes.FileName,
                FileUrl = fileRes.FilePath,
                Status = TemplateUploadStatus.AwaitConfirmed.ToString(),
                ReportPeriodId = uploadReportRequest.PeriodId,
                Version = "",
                ShoppingCentreId = shopingCenter.Id,
            };
            var dateNow = DateTime.UtcNow;
            bool isSuccess = false;
            string lockInstanceKey = $"GenerateNo_{TemplateUploadType.KHTC07}_{uploadReportRequest.ShoppingCentreId}_{reportPeriod?.Id}";
            try
            {
                templateUpload.Version = await GetVersion(lockInstanceKey, uploadReportRequest.Type, reportPeriod, shopingCenter);
                using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
                {
                    try
                    {
                        _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                    && x.ReportPeriodId == reportPeriod.Id
                                                    && x.ShoppingCentreId == uploadReportRequest.ShoppingCentreId
                                                    && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString())
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => dateNow));

                        var propertyInclude = new Dictionary<string, object>();
                        if (uploadReportRequest.AssignedTo.HasValue && uploadReportRequest.AssignedTo != _currentSession.UserId)
                        {
                            templateUpload.AssignedBy = _currentSession.UserId;
                            templateUpload.CreatedBy = uploadReportRequest.AssignedTo;
                            propertyInclude.Add(nameof(ICreatedAuditableEntity.CreatedBy), uploadReportRequest.AssignedTo);
                        }
                        await _templateUploadRepository.InsertAsync(templateUpload);
                        propertyInclude.Add("TemplateUploadId", templateUpload.Id);
                        await _cashOutflowRepository.BulkInsertAsync(fileDataDetails, propertiesToUpdate: propertyInclude);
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
            }
            finally
            {
                _lockInstance.Release(lockInstanceKey);
            }

            _logger.LogInformation("End: UploadTemplateDetailAsync");
            return isSuccess;
        }

        public async Task<IPagedResult<CashOutflowResultDto>> FilterAsync(PagingDto pagingDto, CashOutflowFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.CashOutflow);
            _coreUnitOfWork.Context.CreateObjectIdTempTable($"#{nameof(TempIdQueryData)}", shoppingCentreIds.ToList());
            var queryData = _coreUnitOfWork.Context.TempObjectIds.AsEnumerable();
            var query = from tmp in _templateUploadRepository.Query()
                        join spId in queryData on tmp.ShoppingCentreId equals spId
                        where tmp.Type == filterDto.Type
                        select tmp;
            if (filterDto.ReportPeriodId.HasValue)
            {
                query = query.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
            }
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
            {
                query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
            }
            if (!filterDto.Status.IsNullOrWhiteSpace())
            {
                query = query.Where(x => x.Status == filterDto.Status);
            }
            if (filterDto.CreatedUserId.HasValue)
            {
                query = query.Where(x => x.CreatedBy == filterDto.CreatedUserId);
            }
            if (filterDto.ShoppingCentreId.HasValue)
            {
                query = query.Where(x => x.ShoppingCentreId == filterDto.ShoppingCentreId);
            }
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.CreatedAt)
                                   .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                   .Include(x => x.UserCreated)
                                   .Include(x => x.UserConfirmed)
                                   .Include(x => x.Period)
                                   .Include(x => x.ShoppingCentre)
                                   .ToArrayAsync();
            _coreUnitOfWork.Context.DeleteTempTable($"#{nameof(TempIdQueryData)}");
            var result = new PagedResult<CashOutflowResultDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<CashOutflowResultDto[]>(items),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<CashOutflowDto> GetAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: GetAsync");
            var templateQuery = _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == TemplateUploadType.KHTC07v2.ToString());
            var template = await templateQuery.Include(x => x.UserCreated)
                                              .Include(x => x.UserConfirmed)
                                              .Include(x => x.Period)
                                              .Include(x => x.ShoppingCentre)
                                              .FirstOrDefaultAsync();

            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var templatedto = _mapper.Map<CashOutflowDto>(template);
            var fileHandler = _fileHandlerServiceFactory.GetService(TemplateUploadType.KHTC07v2);
            var (items, columnViewers) = await fileHandler.GetTemplateItemAsync(dto.Id, TemplateUploadType.KHTC07.ToString(), typeof(KHTC07CashOutflow), _coreUnitOfWork, template.ReportPeriodId);
            templatedto.DetailData = items;
            templatedto.ColumnViewers = columnViewers;
            return templatedto;
        }

        private async Task<string> GetVersion(string lockInstanceKey, string templateUploadType, ReportPeriod? reportPeriod, ShoppingCentre? shoppingCentre)
        {
            _logger.LogInformation("Begin: GetVersion");
            GenerateNumberingDto configNumbering = null;
            await _lockInstance.WaitAsync(lockInstanceKey, CommonConstants.DefaultLockInMilliseconds);
            try
            {
                string periodNo = "";
                string numberingTemplate = $"{shoppingCentre?.No}.{reportPeriod.Year.ToString()}.{reportPeriod.Month?.ToString().PadLeft(2, '0')}";
                string numberingType = $"{templateUploadType}_{numberingTemplate}";
                string numberingPrefix = $"{numberingTemplate}.{{count}}";
                configNumbering = await GenerateVersion(templateUploadType, numberingType, numberingPrefix);
            }
            catch (Exception)
            {
                _lockInstance.Release(lockInstanceKey);
                _logger.LogError("ERROR: Cann't get version.");
            }
            _logger.LogInformation("End: GetVersion");
            return configNumbering.NewObjectNo;
        }

        public async Task<GenerateNumberingDto> GenerateVersion(string templateUploadType, string numberingType, string prefix)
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
                    Prefix = prefix,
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

        public async Task<bool> ConfirmTemplateAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: ConfirmTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            var shoppingCentre = await _shoppingCentreRepository.Query(x => x.Id == template.ShoppingCentreId).FirstOrDefaultAsync();

            var dateNow = DateTime.UtcNow;
            template.Status = TemplateUploadStatus.Confirmed.ToString();
            template.ConfirmedAt = dateNow;
            template.ConfirmedBy = _currentSession.UserId;
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _templateUploadRepository.Query(x => x.Type == template.Type
                                                && x.ReportPeriodId == template.ReportPeriodId
                                                && x.ShoppingCentreId == template.ShoppingCentreId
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
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} TTTM {TemplateUploadParamName.ShoppingCentreName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã xác nhận và chuyển phê duyệt. Bấm vào để xem chi tiết.";

                    BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
                    {
                        ModuleName = string.Format($"{template.Type}Report"),
                        Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre == null ? string.Empty : shoppingCentre.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.CashOutflow)),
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

        public async Task<bool> CancelTemplateAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: CancelTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType).FirstOrDefaultAsync();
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
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} của TTTM {TemplateUploadParamName.ShoppingCentreName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            var shoppingCentre = await _shoppingCentreRepository.Query(x => x.Id == template.ShoppingCentreId).FirstOrDefaultAsync();

            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format($"{template.Type}Report"),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                   .Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre == null ? string.Empty : shoppingCentre.Name)
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.CashOutflow)),
                RefId = template.Id.ToString(),
                RefType = template.Type
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> ApproveTemplateAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: ApproveTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType).FirstOrDefaultAsync();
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
            var shoppingCentre = await _shoppingCentreRepository.Query(x => x.Id == template.ShoppingCentreId).FirstOrDefaultAsync();

            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _templateUploadRepository.Query(x => x.Type == template.Type
                                                && x.ReportPeriodId == template.ReportPeriodId
                                                && x.ShoppingCentreId == template.ShoppingCentreId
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
                        notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} TTTM {TemplateUploadParamName.ShoppingCentreName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã phê duyệt. Bấm vào để xem chi tiết.";

                    BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
                    {
                        CreatedBy = template.CreatedBy,
                        ModuleName = string.Format($"{template.Type}Report"),
                        Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                           .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                           .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                           .Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre == null ? string.Empty : shoppingCentre.Name)
                                           .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.CashOutflow)),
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

        public async Task<bool> RefuseTemplateAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: CancelTemplateAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType).FirstOrDefaultAsync();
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
                notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} TTTM {TemplateUploadParamName.ShoppingCentreName} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date}, phiên bản {TemplateUploadParamName.Version} đã hủy bỏ. Bấm vào để xem chi tiết.";

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
            var shoppingCentre = await _shoppingCentreRepository.Query(x => x.Id == template.ShoppingCentreId).FirstOrDefaultAsync();

            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format($"{template.Type}Report"),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.PeriodName, period == null ? "" : period.Name)
                                   .Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre == null ? string.Empty : shoppingCentre.Name)
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.CashOutflow)),
                RefId = template.Id.ToString(),
                RefType = template.Type
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<FileDescription> DownloadTemplateAsync(string type, Dictionary<string, string> dicFilterParams)
        {
            _logger.LogInformation("Begin: DownloadTemplateAsync");
            dicFilterParams.TryGetValue("reportPeriodId", out string strPeriodId);
            var reportPeriodId = Guid.Parse(strPeriodId);
            if (reportPeriodId == Guid.Empty)
                throw new NotSupportedException($"TemplateUploadService of template {type} is required reportPeriodId");

            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(reportPeriodId);
            if (reportPeriod == null)
                throw new BusinessException($"ReportPeriod with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reportPeriod.Type != PeriodType.Month.ToString())
                throw new NotSupportedException($"TemplateUploadService does not support template {TemplateUploadType.KHTC07} with ReportPeriod of {reportPeriod.Type}");

            if (reportPeriod.FinancialPlanStatus != PeriodStatus.Active.ToString())
                throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);

            Enum.TryParse(type, out TemplateUploadType templateUploadType);
            var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
            //var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
            var (fileName, msFileData) = await fileHandler.GetXlsxTemplateFileAsync(
                TemplateUploadType.KHTC07.ToString(),
                typeof(KHTC07CashOutflow),
                dicFilterParams,
                reportPeriod);
            _logger.LogInformation("End: DownloadTemplateAsync");
            return new FileDescription
            {
                ContentType = CommonConstants.XlsxContentType,
                Data = msFileData.ToArray(),
                FileName = fileName
            };
        }

        public async Task<FileDescription> ExportDataAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: ExportDataAsync");
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType).FirstOrDefaultAsync();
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
    }
}
