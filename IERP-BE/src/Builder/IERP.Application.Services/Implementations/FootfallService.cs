using AutoMapper;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;

namespace IERP.Services.Implementations
{
    public class FootfallService : IFootfallService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly ILogger<TemplateUploadService> _logger;

        private readonly INotificationService _notificationService;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private readonly IDataPermissionService _dataPermissionService;

        private IRepository<VH02FootfallDetail> footfallRepository => _coreUnitOfWork.GetRepository<VH02FootfallDetail>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        public FootfallService(
            IMapper mapper,
            IApiSession currentSession,
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            INotificationService notificationService,
            IMenoryCacheManager menoryCacheManager,
            IDataPermissionService dataPermissionService,
            ILogger<TemplateUploadService> logger)
        {
            _mapper = mapper;
            _logger = logger;
            _currentSession = currentSession;
            _coreUnitOfWork = coreUnitOfWork;
            _notificationService = notificationService;
            _menoryCacheManager = menoryCacheManager;
            _dataPermissionService = dataPermissionService;
        }

        public async Task<IPagedResult<VH02FootfallDetailDto>> FilterAsync(PagingDto paging, VH02FootfallFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");

            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.VH02FFReport);
            var query = footfallRepository.Query(x => shoppingCentreIds.Contains(x.ShoppingCentreId))
                                          .Where(x => (filterDto.FromDate == null || filterDto.FromDate.FromUnixTimeStamp() <= x.Date)
                                                   && (filterDto.ToDate == null || filterDto.ToDate.FromUnixTimeStamp() >= x.Date)
                                                   && (filterDto.Status == null || x.Status == filterDto.Status))
                                          .SearchByFields(filterDto.SearchKey, o => o.ShoppingCentre.No, o => o.ShoppingCentre.Name)
                                          .OrderByDescending(o => o.CreatedAt)
                                          .Include(o => o.ShoppingCentre);

            var total = await query.CountAsync();
            var reports = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<VH02FootfallDetailDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<VH02FootfallDetailDto[]>(reports),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<VH02FootfallDetailDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var report = await footfallRepository.Query(o => o.Id == id).Include(o => o.ShoppingCentre).FirstOrDefaultAsync();
            if (report == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<VH02FootfallDetailDto>(report);
        }

        public async Task<bool> CreateAsync(VH02FootfallDetailCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");

            var detail = _mapper.Map<VH02FootfallDetail>(dto);
            await ValidateVH02FootfallDetail(detail);

            await footfallRepository.InsertAsync(detail);

            _logger.LogInformation("End: CreateAsync");
            var isSucess = (await _coreUnitOfWork.CompleteAsync()) > 0;

            var shoppingCentre = await _shoppingCentreRepository.Query().FirstOrDefaultAsync(x => x.Id == detail.ShoppingCentreId);
            string notifyMsg = $"Dữ liệu VH.02.Footfall ngày {TemplateUploadParamName.Date} của {TemplateUploadParamName.ShoppingCentreName} đã xác nhận và chuyển phê duyệt.Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new FootfallNotificationCreateDto()
            {
                ModuleName = FeatureName.VH02FFReport,
                Message = notifyMsg.Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre.Name)
                                   .Replace(TemplateUploadParamName.Date, detail.Date.UtcToLocalTime(_currentSession.TimeZone).ToString("dd/MM/yyyy")),
                RefId = detail.Id.ToString(),
                RefType = TemplateUploadType.VH02.ToString(),
                RefDate = detail.Date,
                RefStatus = detail.Status,
                RefSearchKey = shoppingCentre.No,
                ShoppingCentreId = shoppingCentre.Id
            }));
            return isSucess;
        }

        public async Task<bool> UpdateAsync(VH02FootfallDetailUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var detail = await footfallRepository.FindByIdAsync(dto.Id);
            if (detail == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            detail = _mapper.Map(dto, detail);
            await ValidateVH02FootfallDetail(detail);

            if (detail.Status == VH02FootfallStatus.Expired.ToString())
                detail.Status = VH02FootfallStatus.New.ToString();

            await footfallRepository.UpdateAsync(detail);

            _logger.LogInformation("End: UpdateAsync");
            var isSucess = (await _coreUnitOfWork.CompleteAsync()) > 0;
            var shoppingCentre = await _shoppingCentreRepository.Query().FirstOrDefaultAsync(x => x.Id == detail.ShoppingCentreId);
            string notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date} của {TemplateUploadParamName.ShoppingCentreName} đã xác nhận và chuyển phê duyệt.Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new FootfallNotificationCreateDto()
            {
                ModuleName = FeatureName.VH02FFReport,
                Message = notifyMsg.Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre.Name)
                                   .Replace(TemplateUploadParamName.Date, detail.Date.UtcToLocalTime(_currentSession.TimeZone).ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.VH02FFReport.ToString())),
                RefId = detail.Id.ToString(),
                RefType = TemplateUploadType.VH02.ToString(),
                RefDate = detail.Date,
                RefStatus = detail.Status,
                RefSearchKey = shoppingCentre.No,
                ShoppingCentreId = shoppingCentre.Id
            }));
            return isSucess;
        }

        private async Task<bool> ValidateVH02FootfallDetail(VH02FootfallDetail report)
        {
            var shoppingCentreIds = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.VH02FFReport);
            if (!shoppingCentreIds.Contains(report.ShoppingCentreId))
                throw new BusinessException("Invalid permission in currently selected shopping centre.", AppErrorCode.SHOPPING_CENTRE_INVALID_PERMISSION);

            if (report.TotalCustomerQty < 0  || report.TotalCustomerQty < 0)
                throw new BusinessException("Invalid vh.02.footfall report detail", AppErrorCode.NUMBER_MUST_BE_LARGER_THAN_ZERO);

            var startDate = report.Date.GetBeginOfUTCDate(_currentSession.TimeZone);
            var endDate = report.Date.GetEndOfUTCDate(_currentSession.TimeZone);

            var detail = await footfallRepository.Query(x => x.ShoppingCentreId == report.ShoppingCentreId && x.Date >= startDate && x.Date <= endDate && x.Id != report.Id).FirstOrDefaultAsync();
            if (detail != null)
                throw new BusinessException("Duplicate vh.02.footfall detail", AppErrorCode.DUPLICATE_VH02_FOOTFALL_DETAIL);

            //apply only for updating
            if (report.Id != Guid.Empty && (VH02FootfallStatus.Confirmed.ToString().Equals(report.Status)))
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            return true;
        }

        public async Task<bool> CompleteAsync(Guid[] dtos)
        {
            _logger.LogInformation("Begin: CompleteAsync");

            var reports = await footfallRepository.Query(x => dtos.Contains(x.Id)).ToListAsync();
            if (reports == null)
                throw new BusinessException($"Objects not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reports.Any(x => !VH02FootfallStatus.New.ToString().Equals(x.Status)))
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var shoppingCentreIds = reports.Select(x => x.ShoppingCentreId).Distinct().ToList();
            var permissions = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.VH02FFReport);

            var invalidPermissions = shoppingCentreIds.Where(x => !permissions.Contains(x)).Any();
            if (invalidPermissions)
                throw new BusinessException("Invalid permission in currently selected shopping centre.", AppErrorCode.SHOPPING_CENTRE_INVALID_PERMISSION);

            reports.All(x =>
            {
                x.Status = VH02FootfallStatus.InEffect.ToString();
                return true;
            });

            await footfallRepository.BulkUpdateAsync(reports);


            var shoppingCentres = await _shoppingCentreRepository.Query(x => shoppingCentreIds.Contains(x.Id)).ToListAsync();

            foreach (var report in reports)
            {
                var shoppingCentre = shoppingCentres.FirstOrDefault(x => x.Id == report.ShoppingCentreId);
                string notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date} của {TemplateUploadParamName.ShoppingCentreName} đã phê duyệt.Bấm vào để xem chi tiết.";
                var startDate = report.Date.GetBeginOfUTCDate(_currentSession.TimeZone);
                BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new FootfallNotificationCreateDto()
                {
                    CreatedBy = report.CreatedBy,
                    ModuleName = FeatureName.VH02FFReport,
                    Message = notifyMsg.Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre.Name)
                                       .Replace(TemplateUploadParamName.Date, report.Date.UtcToLocalTime(_currentSession.TimeZone).ToString("dd/MM/yyyy"))
                                       .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.VH02FFReport.ToString())),
                    RefId = report.Id.ToString(),
                    RefType = TemplateUploadType.VH02.ToString(),
                    RefDate = report.Date,
                    RefStatus = report.Status,
                    RefSearchKey = shoppingCentre.No,
                    ShoppingCentreId = shoppingCentre.Id
                }));
            }
            _logger.LogInformation("End: CompleteAsync");
            return true;
        }

        public async Task<bool> RejectAsync(Guid[] dtos)
        {
            _logger.LogInformation("Begin: CompleteAsync");
            var reports = await footfallRepository.Query(x => dtos.Contains(x.Id)).ToListAsync();
            if (reports == null)
                throw new BusinessException($"Objects not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reports.Any(x => !VH02FootfallStatus.New.ToString().Equals(x.Status)))
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var shoppingCentreIds = reports.Select(x => x.ShoppingCentreId).Distinct().ToList();

            var permissions = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.VH02FFReport);

            var invalidPermissions = shoppingCentreIds.Where(x => !permissions.Contains(x)).Any();
            if (invalidPermissions)
                throw new BusinessException("Invalid permission in currently selected shopping centre.", AppErrorCode.SHOPPING_CENTRE_INVALID_PERMISSION);

            reports.All(x =>
            {
                x.Status = VH02FootfallStatus.Expired.ToString();
                return true;
            });

            await footfallRepository.BulkUpdateAsync(reports);

            var shoppingCentres = await _shoppingCentreRepository.Query(x => shoppingCentreIds.Contains(x.Id)).ToListAsync();

            foreach (var report in reports)
            {
                var shoppingCentre = shoppingCentres.FirstOrDefault(x => x.Id == report.ShoppingCentreId);
                string notifyMsg = $"Dữ liệu {TemplateUploadParamName.ModuleName} ngày {TemplateUploadParamName.Date} của {TemplateUploadParamName.ShoppingCentreName} đã từ chối.Bấm vào để xem chi tiết.";
                BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new FootfallNotificationCreateDto()
                {
                    CreatedBy = report.CreatedBy,
                    ModuleName = FeatureName.VH02FFReport,
                    Message = notifyMsg.Replace(TemplateUploadParamName.ShoppingCentreName, shoppingCentre.Name)
                                       .Replace(TemplateUploadParamName.Date, report.Date.UtcToLocalTime(_currentSession.TimeZone).ToString("dd/MM/yyyy"))
                                       .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.VH02FFReport.ToString())),
                    RefId = report.Id.ToString(),
                    RefType = TemplateUploadType.VH02.ToString(),
                    RefDate = report.Date,
                    RefStatus = report.Status,
                    RefSearchKey = shoppingCentre.No,
                    ShoppingCentreId = shoppingCentre.Id
                }));
            }
            _logger.LogInformation("End: CompleteAsync");
            return true;
        }

        public async Task<IPagedResult<VH02FootfallDetailOverviewDto>> FilterOverviewAsync(PagingDto paging, VH02FootfallOverviewFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var permissions = await _dataPermissionService.GetShoppingCentrePermissionAsync(FeatureName.VH02FFReport);
            var query = _shoppingCentreRepository.Query(x => permissions.Contains(x.Id))
                                                 .SearchByFields(filterDto.SearchKey, o => o.No, o => o.Name)
                                                 .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var shoppingCentres = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var shoppingCentreIds = shoppingCentres.Select(x => x.Id).ToList();
            var reports = await footfallRepository.Query(x => shoppingCentreIds.Contains(x.ShoppingCentreId)
                                                   && (filterDto.FromDate == null || filterDto.FromDate.FromUnixTimeStamp() <= x.Date)
                                                   && (filterDto.ToDate == null || filterDto.ToDate.FromUnixTimeStamp() >= x.Date)).ToListAsync();

            var items = new List<VH02FootfallDetailOverviewDto>();

            shoppingCentres.All(x =>
            {
                var item = new VH02FootfallDetailOverviewDto();
                item.ShoppingCentre = _mapper.Map<ShoppingCentreDto>(x);
                item.Dates = _mapper.Map<VH02FootfallDetailOverviewItemDto[]>(reports.Where(o => o.ShoppingCentreId == x.Id).OrderBy(o => o.Date));

                items.Add(item);
                return true;
            });

            var result = new PagedResult<VH02FootfallDetailOverviewDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = items.ToArray(),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }
    }
}
