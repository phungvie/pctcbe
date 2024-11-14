using AutoMapper;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SqlKata.Execution;
using Syncfusion.XlsIO;
using System.Data;
using System.Reflection;
using System.Text.Json;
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
using IERP.Common.Libraries.LockProvider;
using IERP.Common.Models.Common;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;

namespace IERP.Services.Implementations
{
    public class TemplateUploadService : ITemplateUploadService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly INumberingService _numberingService;

        private readonly INotificationService _notificationService;

        private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IFileHandlerServiceFactory _fileHandlerServiceFactory;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly ILogger<TemplateUploadService> _logger;

        private IRepository<TemplateConfig> _templateConfigRepository => _coreUnitOfWork.GetRepository<TemplateConfig>();

        private IRepository<TemplateUpload> _templateUploadRepository => _coreUnitOfWork.GetRepository<TemplateUpload>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private static ConcurrentThreadLocker<string> _lockInstance = new ConcurrentThreadLocker<string>();
        private IRepository<ShoppingCentre> _shoppingCenterRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();
        private readonly IDataPermissionService _dataPermissionService;


        public TemplateUploadService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            INumberingService numberingService,
            INotificationService notificationService,
            IMenoryCacheManager menoryCacheManager,
            IServiceScopeFactory serviceScopeFactory,
            IFileHandlerServiceFactory fileHandlerServiceFactory,
            IMapper mapper,
            IApiSession currentSession,
            IDataPermissionService dataPermissionService,
            ILogger<TemplateUploadService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _numberingService = numberingService;
            _notificationService = notificationService;
            _menoryCacheManager = menoryCacheManager;
            _fileHandlerServiceFactory = fileHandlerServiceFactory;
            _serviceScopeFactory = serviceScopeFactory;
            _mapper = mapper;
            _currentSession = currentSession;
            _dataPermissionService = dataPermissionService;
            _logger = logger;
        }

        public async Task<bool> ImportDataAsync(UploadReportRequest uploadReportRequest)
        {
            _logger.LogInformation("Begin: ImportDataAsync");

            var templateConfig = await _templateConfigRepository.Query(x => x.Type == uploadReportRequest.Type).FirstOrDefaultAsync();
            if (templateConfig == null)
                throw new NotSupportedException($"TemplateUploadService does not support template {uploadReportRequest.Type}");

            ReportPeriod reportPeriod = null;
            if (templateConfig.IsRequiredPeriod)
            {
                if (!uploadReportRequest.ApproveDate.HasValue)
                {
                    if (!uploadReportRequest.PeriodId.HasValue)
                        throw new NotSupportedException($"TemplateUploadService of template {uploadReportRequest.Type} is required reportPeriodId");

                    reportPeriod = await _reportPeriodRepository.FindByIdAsync(uploadReportRequest.PeriodId);
                    if (reportPeriod == null)
                        throw new BusinessException($"Object with id = {uploadReportRequest.PeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                    if (reportPeriod.Type != templateConfig.PeriodType)
                        throw new NotSupportedException($"TemplateUploadService does not support template {uploadReportRequest.Type} with ReportPeriod of {reportPeriod.Type}");

                    var statusProp = typeof(ReportPeriod).GetProperty(templateConfig.PropStatusCheck);
                    var periodStatus = statusProp?.GetValue(reportPeriod)?.ToString();
                    if (periodStatus != PeriodStatus.Active.ToString())
                        throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);
                }
                else
                {
                    var checkHasReportPeriodOfMonth = await _reportPeriodRepository.ExistAsync(m => m.Year == uploadReportRequest.ApproveDate.Value.Year
                        && m.Month == uploadReportRequest.ApproveDate.Value.Month
                        && m.OperationalManagementStatus == "Active");
                    if (!checkHasReportPeriodOfMonth)
                        throw new BusinessException($"Ngày báo cáo {uploadReportRequest.ApproveDate.ToString("dd/MM/yyyy")} không tồn tại kỳ báo cáo nào", AppErrorCode.OBJECT_NOT_FOUND);
                }
            }
            Enum.TryParse(uploadReportRequest.Type, out TemplateUploadType templateUploadType);

            ShoppingCentre shoppingCenter = null;
            if (uploadReportRequest.ShoppingCenterId.HasValue && uploadReportRequest.ShoppingCenterId != Guid.Empty)
            {
                shoppingCenter = await _shoppingCenterRepository.Query(x => x.Id == uploadReportRequest.ShoppingCenterId).FirstOrDefaultAsync();
                if (shoppingCenter == null)
                    throw new BusinessException($"ShopingCenter Object with id = {uploadReportRequest.ShoppingCenterId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                // var queryUserId = _currentSession.UserId;
                var shoppingCenterIds = await _dataPermissionService.GetShoppingCentrePermissionByUserAsync($"{uploadReportRequest.Type}Report", _currentSession.UserId);
                if (!shoppingCenterIds.Contains(shoppingCenter.Id))
                    throw new BusinessException("Invalid permission in currently selected shopping centre.", AppErrorCode.SHOPPING_CENTRE_INVALID_PERMISSION);
            }

            var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
            var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
            var itemDetailRepository = _fileHandlerServiceFactory.GetDynamicRepository(templateUploadType, itemType, _coreUnitOfWork);
            var fileRes = await fileHandler.GetDataFromXlsxFileAsync(uploadReportRequest.FileDto.File, uploadReportRequest.Type, itemType, reportPeriod);

            if (shoppingCenter != null)
            {   
                if(uploadReportRequest.Type == "CN02")
                {
                    var propertyName = itemType.GetProperty("ShoppingCenterName");
                    if (propertyName != null)
                    {
                        var json = JsonSerializer.Serialize(fileRes.Data);
                        var fileDataDetails = JsonSerializer.Deserialize<List<ShoppingCenterJsonvalueDto>>(json);
                        var hasMoreShoppingCenter = fileDataDetails.Where(x => x.ShoppingCenterName != shoppingCenter.Name).Any();
                        if (hasMoreShoppingCenter)
                        throw new BusinessException($"The file has ShoppingCenter Data that does not match the selected content {shoppingCenter.Name}!", AppErrorCode.INVALID_TTTM_DATA_IN_FILE);
                    }
               
                }
                else 
                {
                    var propertyName1 = itemType.GetProperty("ShoppingCenterNo");
                    if (propertyName1 != null)
                    {
                        var json = JsonSerializer.Serialize(fileRes.Data);
                        var fileDataDetails = JsonSerializer.Deserialize<List<ShoppingCenterJsonvalueDto>>(json);
                        var hasMoreShoppingCenter = fileDataDetails.Where(x => x.ShoppingCenterNo != shoppingCenter.No).Any();
                        if (hasMoreShoppingCenter)
                            throw new BusinessException($"The file has ShoppingCenter Data that does not match the selected content {shoppingCenter.No}!", AppErrorCode.INVALID_TTTM_DATA_IN_FILE);

                    }
                }
            }

            var templateUpload = new TemplateUpload()
            {
                Type = uploadReportRequest.Type,
                Name = fileRes.FileName,
                FileUrl = fileRes.FilePath,
                Status = TemplateUploadStatus.AwaitConfirmed.ToString(),
                ReportPeriodId = templateConfig.IsRequiredPeriod ? uploadReportRequest.PeriodId : null,
                Version = "",
                ApproveDate = uploadReportRequest.ApproveDate,
                ShoppingCentreId = shoppingCenter != null ? shoppingCenter.Id : null
            };
            var dateNow = DateTime.UtcNow;
            bool isSuccess = false;
            string lockInstanceKey = $"GenerateNo_{templateUploadType}_{reportPeriod?.Id}";
            try
            {
                templateUpload.Version = await GetVersion(lockInstanceKey, uploadReportRequest.Type, reportPeriod, uploadReportRequest.ApproveDate, shoppingCenter?.No);
                using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
                {
                    try
                    {
                        if (uploadReportRequest.Type == "TTKD01")
                        {
                            _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                    && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
                                                    && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString()
                                                    && uploadReportRequest.ApproveDate <= x.ApproveDate)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else if (uploadReportRequest.Type == "AN02")
                        {
                            _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                    && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
                                                    && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString()
                                                    && uploadReportRequest.ApproveDate == x.ApproveDate
                                                    && x.ShoppingCentreId == uploadReportRequest.ShoppingCenterId)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else if (uploadReportRequest.Type == "KT01" || uploadReportRequest.Type == "AN01" || uploadReportRequest.Type == "TK01" || uploadReportRequest.Type == "TTKD02" || uploadReportRequest.Type == "HTGH01" || uploadReportRequest.Type == "CN02" || uploadReportRequest.Type == "HK01" || uploadReportRequest.Type == "HK02" || uploadReportRequest.Type == "CAPEX01" || uploadReportRequest.Type == "HK01")
                        {
                            _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                            && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
                                                            && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString()
                                                            && x.ShoppingCentreId == uploadReportRequest.ShoppingCenterId)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else
                        {
                            _templateUploadRepository.Query(x => x.Type == uploadReportRequest.Type
                                                && (reportPeriod == null ? x.ReportPeriodId == null : x.ReportPeriodId == reportPeriod.Id)
                                                && x.Status == TemplateUploadStatus.AwaitConfirmed.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                        }

                        await _templateUploadRepository.InsertAsync(templateUpload);
                        var propertyInclude = new Dictionary<string, object>()
                        {
                            { "TemplateUploadId", templateUpload.Id },
                        };
                        MethodInfo bulkInsertMethod = itemDetailRepository.GetType().GetMethod("BulkInsertAsync");
                        var taskInsert = (Task)bulkInsertMethod.Invoke(itemDetailRepository, new object[] { fileRes.Data, propertyInclude, true });
                        await taskInsert.ConfigureAwait(false);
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

        public async Task<IPagedResult<TemplateUploadResultDto>> FilterAsync(PagingDto pagingDto, TemplateUploadFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _templateUploadRepository.Query(x => x.Type == filterDto.Type);
            var queryItemInEffect = _templateUploadRepository.Query(x => x.Type == filterDto.Type);

            var shoppingCenterIds = await _dataPermissionService.GetShoppingCentrePermissionByUserAsync($"{filterDto.Type}Report", _currentSession.UserId);
            query = query.Where(x => x.ShoppingCentreId == null || shoppingCenterIds.Contains((Guid)x.ShoppingCentreId));
            queryItemInEffect = queryItemInEffect.Where(x => x.ShoppingCentreId == null || shoppingCenterIds.Contains((Guid)x.ShoppingCentreId));

            if (filterDto.ReportPeriodId.HasValue)
            {
                query = query.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
                queryItemInEffect = queryItemInEffect.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
            }
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
            {
                query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
                queryItemInEffect = queryItemInEffect.SearchByFields(filterDto.SearchKey, x => x.Name);
            }
            if (!filterDto.Status.IsNullOrWhiteSpace())
                query = query.Where(x => x.Status == filterDto.Status);

            if (filterDto.ApproveDate.HasValue)
            {
                if(filterDto.Type == "AN02")
                {
                    query = query.Where(x => x.ApproveDate.Value.Month == filterDto.ApproveDate.Value.Month && x.ApproveDate.Value.Year == filterDto.ApproveDate.Value.Year);
                }
                else if (!filterDto.Status.IsNullOrWhiteSpace() && filterDto.Status != TemplateUploadStatus.InEffect.ToString())
                    query = query.Where(x => x.ApproveDate == filterDto.ApproveDate);
                else
                    query = query.Where(x => x.ApproveDate >= filterDto.ApproveDate);
            }

            if (filterDto.CreatedAt.HasValue)
            {
                query = query.Where(x => x.CreatedAt.Value.Month == filterDto.CreatedAt.Value.Month && x.CreatedAt.Value.Year == filterDto.CreatedAt.Value.Year);
            }

            if (filterDto.CreatedBy.HasValue)
            {
                query = query.Where(x => x.CreatedBy == filterDto.CreatedBy);
            }

            if (filterDto.ConfirmedBy.HasValue)
            {
                query = query.Where(x => x.ConfirmedBy == filterDto.ConfirmedBy);
            }

            if (filterDto.ShoppingCenterId.HasValue)
            {
                query = query.Where(x => x.ShoppingCentreId == filterDto.ShoppingCenterId);
            }

            var strQuery = query.ToQueryString();
            var items = await query.OrderByDescending(x => x.CreatedAt)
                                   .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                   .Include(x => x.UserCreated)
                                   .Include(x => x.UserConfirmed)
                                   .Include(x => x.Period)
                                   .Include(x => x.ShoppingCentre)
                                   .ToArrayAsync();

            var inEffectItem = await queryItemInEffect.Where(x => x.Status == TemplateUploadStatus.InEffect.ToString())
                                                      .Include(x => x.UserCreated)
                                                      .Include(x => x.UserConfirmed)
                                                      .Include(x => x.Period)
                                                      .Include(x => x.ShoppingCentre)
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

        public async Task<TemplateUploadResultDto[]> FilterAsync(TemplateUploadFilterDto filterDto)
        {
            var query = _templateUploadRepository.Query(x => x.Type == filterDto.Type);
            var queryItemInEffect = _templateUploadRepository.Query(x => x.Type == filterDto.Type);

            var shoppingCenterIds = await _dataPermissionService.GetShoppingCentrePermissionByUserAsync($"{filterDto.Type}Report", _currentSession.UserId);
            query = query.Where(x => x.ShoppingCentreId == null || shoppingCenterIds.Contains((Guid)x.ShoppingCentreId));
            queryItemInEffect = queryItemInEffect.Where(x => x.ShoppingCentreId == null || shoppingCenterIds.Contains((Guid)x.ShoppingCentreId));

            if (filterDto.ReportPeriodId.HasValue)
            {
                query = query.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
                queryItemInEffect = queryItemInEffect.Where(x => x.ReportPeriodId == filterDto.ReportPeriodId);
            }
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
            {
                query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
                queryItemInEffect = queryItemInEffect.SearchByFields(filterDto.SearchKey, x => x.Name);
            }
            if (!filterDto.Status.IsNullOrWhiteSpace())
                query = query.Where(x => x.Status == filterDto.Status);

            if (filterDto.ApproveDate.HasValue)
            {
                if(filterDto.Type == "AN02")
                {
                    query = query.Where(x => x.ApproveDate == filterDto.ApproveDate);
                }
                else if (!filterDto.Status.IsNullOrWhiteSpace() && filterDto.Status != TemplateUploadStatus.InEffect.ToString())
                    query = query.Where(x => x.ApproveDate == filterDto.ApproveDate);
                else
                    query = query.Where(x => x.ApproveDate >= filterDto.ApproveDate);
            }

            if (filterDto.CreatedAt.HasValue)
            {
                query = query.Where(x => x.CreatedAt.Value.Month == filterDto.CreatedAt.Value.Month && x.CreatedAt.Value.Year == filterDto.CreatedAt.Value.Year);
            }

            if (filterDto.CreatedBy.HasValue)
            {
                query = query.Where(x => x.CreatedBy == filterDto.CreatedBy);
            }

            if (filterDto.ConfirmedBy.HasValue)
            {
                query = query.Where(x => x.ConfirmedBy == filterDto.ConfirmedBy);
            }

            if (filterDto.ShoppingCenterId.HasValue)
            {
                query = query.Where(x => x.ShoppingCentreId == filterDto.ShoppingCenterId);
            }

            var strQuery = query.ToQueryString();
            var items = await query.OrderByDescending(x => x.CreatedAt)
                                   .Include(x => x.UserCreated)
                                   .Include(x => x.UserConfirmed)
                                   .Include(x => x.Period)
                                   .Include(x => x.ShoppingCentre)
                                   .ToArrayAsync();

            return _mapper.Map<TemplateUploadResultDto[]>(items);
        }

        public async Task<TemplateUploadDto> GetAsync(TemplateUploadReqDto dto)
        {
            _logger.LogInformation("Begin: GetAsync");
            var templateQuery = _templateUploadRepository.Query(x => x.Id == dto.Id && x.Type == dto.TemplateType);
            var template = await templateQuery.Include(x => x.UserCreated)
                                              .Include(x => x.UserConfirmed)
                                              .Include(x => x.Period)
                                              .Include(x => x.ShoppingCentre)
                                              .FirstOrDefaultAsync();

            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var templatedto = _mapper.Map<TemplateUploadDto>(template);
            Enum.TryParse(template.Type, out TemplateUploadType templateUploadType);
            var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
            var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
            var (items, columnViewers) = await fileHandler.GetTemplateItemAsync(dto.Id, template.Type, itemType, _coreUnitOfWork, template.ReportPeriodId);
            templatedto.DetailData = items;
            templatedto.ColumnViewers = columnViewers;
            return templatedto;
        }

        private async Task<string> GetVersion(string lockInstanceKey, string templateUploadType, ReportPeriod? reportPeriod, DateTime? approveDate, string shoppingCenterNo)
        {
            _logger.LogInformation("Begin: GetVersion");
            GenerateNumberingDto configNumbering = null;
            await _lockInstance.WaitAsync(lockInstanceKey, CommonConstants.DefaultLockInMilliseconds);
            try
            {
                string periodNo = "";
                string numberingType = "";
                string prefix = "";

                if (reportPeriod == null && !approveDate.HasValue)
                {
                    numberingType = templateUploadType;
                }
                if (reportPeriod != null && reportPeriod.Month == null && !approveDate.HasValue)
                {
                    periodNo = string.Format("{0}", reportPeriod.Year.ToString());
                    numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
                }
                if (reportPeriod != null && reportPeriod.Month != null && !approveDate.HasValue)
                {
                    if (String.IsNullOrEmpty(shoppingCenterNo))
                    {
                        periodNo = string.Format("{0}.{1}", reportPeriod.Year.ToString(), reportPeriod.Month?.ToString().PadLeft(2, '0'));
                        numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
                    }
                    else
                    {
                        periodNo = string.Format("{0}.{1}.{2}", shoppingCenterNo, reportPeriod.Year.ToString(), reportPeriod.Month?.ToString().PadLeft(2, '0'));
                        numberingType = string.Format("{0}_{1}", templateUploadType, periodNo);
                    }
                }

                if (approveDate.HasValue)
                {
                    if (String.IsNullOrEmpty(shoppingCenterNo))
                    {
                        prefix = $"{approveDate.ToString("yyyy.MM.dd")}.{{count}}";
                        numberingType = $"{templateUploadType}_{approveDate.ToString("yyyy.MM.dd")}";
                    }
                    else
                    {
                        prefix = $"{shoppingCenterNo}.{approveDate.ToString("yyyy.MM.dd")}.{{count}}";
                        numberingType = $"{templateUploadType}_{shoppingCenterNo}.{approveDate.ToString("yyyy.MM.dd")}";
                    }
                }
                else
                {
                    var count = 0;
                    prefix = periodNo.IsNullOrWhiteSpace() ? "{count}" : periodNo + ".{count}";
                }

                configNumbering = await GenerateVersion(templateUploadType, numberingType, prefix);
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
                    Prefix = prefix, //periodNo.IsNullOrWhiteSpace() ? "{count}" : periodNo + ".{count}",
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
            var template = await _templateUploadRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != TemplateUploadStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();

            var dateNow = DateTime.UtcNow;
            template.Status = TemplateUploadStatus.Confirmed.ToString();
            template.ConfirmedAt = dateNow;
            template.ConfirmedBy = _currentSession.UserId;
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    if (template.Type == "TTKD01")
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                                && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                && x.Status == TemplateUploadStatus.Confirmed.ToString()
                                                && template.ApproveDate <= x.ApproveDate)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                    }
                    else if (template.Type == "AN02")
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                                && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                && x.Status == TemplateUploadStatus.Confirmed.ToString()
                                                && x.ApproveDate == template.ApproveDate
                                                && x.ShoppingCentreId == template.ShoppingCentreId)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                    }
                    else if (template.Type == "KT01" || template.Type == "AN01" || template.Type == "TK01" || template.Type == "TTKD02" || template.Type == "HTGH01" || template.Type == "CN02" || template.Type == "HK01" || template.Type == "HK02" || template.Type == "CAPEX01" || template.Type == "HK01")
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                                        && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                        && x.Status == TemplateUploadStatus.Confirmed.ToString()
                                                        && x.ShoppingCentreId == template.ShoppingCentreId)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                        .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                        .SetProperty(x => x.ModifiedAt, x => dateNow));
                    }
                    else
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                            && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                            && x.Status == TemplateUploadStatus.Confirmed.ToString())
                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                        .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                        .SetProperty(x => x.ModifiedAt, x => dateNow));

                    }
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
                        RefType = template.Type,
                        ShoppingCenterId = template.ShoppingCentreId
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
                RefType = template.Type,
                ShoppingCenterId = template.ShoppingCentreId
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> ApproveTemplateAsync(TemplateUploadReqDto dto)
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
                    if (template.Type == "TTKD01")
                    {
                        var expiryDate = template.ApproveDate == null ? DateTime.Now.AddDays(-1) : ((DateTime) template.ApproveDate).AddDays(-1);

						_templateUploadRepository.Query(x => x.Type == template.Type
                                                && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                && template.ApproveDate < x.ApproveDate)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

						_templateUploadRepository.Query(x => x.Type == template.Type
												&& (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
												&& x.Status == TemplateUploadStatus.InEffect.ToString()
												&& template.ApproveDate >= x.ApproveDate)
												.ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
															.SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
															.SetProperty(x => x.ModifiedAt, x => dateNow)
															.SetProperty(x => x.ExpiryDate, x => expiryDate));
					}
                    else if (template.Type == "AN02")
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                                && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                && x.ApproveDate == template.ApproveDate
                                                && x.ShoppingCentreId == template.ShoppingCentreId)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                    }
                    else if (template.Type == "KT01" || template.Type == "AN01" || template.Type == "TK01" || template.Type == "TTKD02" || template.Type == "HTGH01" || template.Type == "CN02" || template.Type == "HK01" || template.Type == "HK02" || template.Type == "CAPEX01" || template.Type == "HK01")
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                                        && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                        && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                        && x.ShoppingCentreId == template.ShoppingCentreId)
                                                .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                        .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                        .SetProperty(x => x.ModifiedAt, x => dateNow));
                    }
                    else
                    {
                        _templateUploadRepository.Query(x => x.Type == template.Type
                                            && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                            && x.Status == TemplateUploadStatus.InEffect.ToString())
                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                        .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                        .SetProperty(x => x.ModifiedAt, x => dateNow));

                    }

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
                        RefType = template.Type,
                        ShoppingCenterId = template.ShoppingCentreId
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

        public async Task<bool> ApproveMultiTemplateAsync(string templateType, List<Guid> dtos, bool isAllTemplate = false)
        {
            List<TemplateUpload> templateUploads = new List<TemplateUpload>();
            var dateNow = DateTime.UtcNow;
            if(isAllTemplate)
            {
                var data = await _templateUploadRepository.Query(x => x.Type == templateType && x.Status == TemplateUploadStatus.Confirmed.ToString()).ToListAsync();
                foreach(var template in data)
                {
                    template.Status = TemplateUploadStatus.InEffect.ToString();
                    template.ConfirmedAt = dateNow;
                    template.ConfirmedBy = _currentSession.UserId;
                    templateUploads.Add(template);
                }
            }
            else
            {
                foreach(var templateId in dtos)
                {
                    var template = await _templateUploadRepository.Query(x => x.Id == templateId && x.Type == templateType).FirstOrDefaultAsync();
                    if (template == null)
                        throw new BusinessException($"Object with id = {templateId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                    if (template.Status != TemplateUploadStatus.Confirmed.ToString())
                        throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

                    template.Status = TemplateUploadStatus.InEffect.ToString();
                    template.ConfirmedAt = dateNow;
                    template.ConfirmedBy = _currentSession.UserId;
                    templateUploads.Add(template);
                }
            }
            
            bool isSuccess = false;

            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    foreach(var template in templateUploads)
                    {
                        if (template.Type == "TTKD01")
                        {
                            _templateUploadRepository.Query(x => x.Type == template.Type
                                                    && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                    && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                    && template.ApproveDate <= x.ApproveDate)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else if (template.Type == "AN02")
                        {
                            _templateUploadRepository.Query(x => x.Type == template.Type
                                                    && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                    && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                    && x.ApproveDate == template.ApproveDate
                                                    && x.ShoppingCentreId == template.ShoppingCentreId)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else if (template.Type == "KT01" || template.Type == "AN01" || template.Type == "TK01" || template.Type == "TTKD02" || template.Type == "HTGH01" || template.Type == "CN02" || template.Type == "HK01" || template.Type == "HK02" || template.Type == "CAPEX01" || template.Type == "HK01")
                        {
                            _templateUploadRepository.Query(x => x.Type == template.Type
                                                            && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                            && x.Status == TemplateUploadStatus.InEffect.ToString()
                                                            && x.ShoppingCentreId == template.ShoppingCentreId)
                                                    .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));
                        }
                        else
                        {
                            _templateUploadRepository.Query(x => x.Type == template.Type
                                                && (template.ReportPeriodId == null ? x.ReportPeriodId == null : x.ReportPeriodId == template.ReportPeriodId)
                                                && x.Status == TemplateUploadStatus.InEffect.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                        }
                    }
                    await _templateUploadRepository.BulkUpdateAsync(templateUploads);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();

                    foreach(var template in templateUploads)
                    {
                        var period = await _reportPeriodRepository.Query(x => x.Id == template.ReportPeriodId).FirstOrDefaultAsync();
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
                            RefType = template.Type,
                            ShoppingCenterId = template.ShoppingCentreId
                        }));
                    }
                }
                catch(Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }

            return isSuccess;
        }

        public async Task<bool> RefuseTemplateAsync(TemplateUploadReqDto dto)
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
                RefType = template.Type,
                ShoppingCenterId = template.ShoppingCentreId
            }));
            _logger.LogInformation("End: CancelTemplateAsync");
            return isSuccess;
        }

        public async Task<bool> RefuseMultiTemplateAsync(string templateType, List<Guid> dtos, bool isAllTemplate = false)
        {
            List<TemplateUpload> templateUploads = new List<TemplateUpload>();
            var dateNow = DateTime.UtcNow;
            if(isAllTemplate)
            {
                var data = await _templateUploadRepository.Query(x => x.Type == templateType && x.Status == TemplateUploadStatus.Confirmed.ToString()).ToListAsync();
                foreach(var template in data)
                {
                    template.Status = TemplateUploadStatus.Canceled.ToString();
                    template.ConfirmedAt = dateNow;
                    template.ConfirmedBy = _currentSession.UserId;
                    templateUploads.Add(template);
                }
            }
            else
            {
                foreach(var templateId in dtos)
                {
                    var template = await _templateUploadRepository.Query(x => x.Id == templateId && x.Type == templateType).FirstOrDefaultAsync();
                    if (template == null)
                        throw new BusinessException($"Object with id = {templateId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                    if (template.Status != TemplateUploadStatus.Confirmed.ToString())
                        throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);
                    template.Status = TemplateUploadStatus.Canceled.ToString();
                    template.ConfirmedAt = dateNow;
                    template.ConfirmedBy = _currentSession.UserId;
                    templateUploads.Add(template);
                }
            }
            await _templateUploadRepository.BulkUpdateAsync(templateUploads);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;

            foreach(var template in templateUploads)
            {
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
                    RefType = template.Type,
                    ShoppingCenterId = template.ShoppingCentreId
                }));
            }
            
            return isSuccess;
        }

        public async Task<FileDescription> DownloadTemplateAsync(string type, Dictionary<string, string> dicFilterParams)
        {
            _logger.LogInformation("Begin: DownloadTemplateAsync");
            var templateConfig = await _templateConfigRepository.Query(x => x.Type == type).FirstOrDefaultAsync();
            if (templateConfig == null)
                throw new NotSupportedException($"TemplateUploadService does not support template {type}");

            ReportPeriod? reportPeriod = null;
            if (templateConfig.IsRequiredPeriodWhenExport == true)
            {
                dicFilterParams.TryGetValue("reportPeriodId", out string strPeriodId);
                var reportPeriodId = Guid.Parse(strPeriodId);
                if (reportPeriodId == Guid.Empty)
                    throw new NotSupportedException($"TemplateUploadService of template {type} is required reportPeriodId");

                reportPeriod = await _reportPeriodRepository.FindByIdAsync(reportPeriodId);
                if (reportPeriod == null)
                    throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                if (reportPeriod.Type != templateConfig.PeriodType)
                    throw new NotSupportedException($"TemplateUploadService does not support template {type} with ReportPeriod of {reportPeriod.Type}");

                var statusProp = typeof(ReportPeriod).GetProperty(templateConfig.PropStatusCheck);
                var periodStatus = statusProp?.GetValue(reportPeriod)?.ToString();
                if (periodStatus != PeriodStatus.Active.ToString())
                    throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);
            }
            Enum.TryParse(type, out TemplateUploadType templateUploadType);
            var fileHandler = _fileHandlerServiceFactory.GetService(templateUploadType);
            var itemType = _fileHandlerServiceFactory.GetFileItemType(templateUploadType);
            var (fileName, msFileData) = await fileHandler.GetXlsxTemplateFileAsync(type, itemType, dicFilterParams, reportPeriod);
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
    }
}
