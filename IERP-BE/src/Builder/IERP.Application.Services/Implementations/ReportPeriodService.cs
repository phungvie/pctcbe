using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Helpers;
using IERP.Common.Models.Common;
using IERP.Common.Models.External;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;

namespace IERP.Services.Implementations
{
    public class ReportPeriodService : IReportPeriodService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<ReportPeriodService> _logger;

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<PeriodDataSourceConfig> _reportdsRepository => _coreUnitOfWork.GetRepository<PeriodDataSourceConfig>();

        private readonly IPeriodDataSourceConfigService _periodDataSourceConfigService;

        public ReportPeriodService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            IPeriodDataSourceConfigService periodDataSourceConfigService,
            ILogger<ReportPeriodService> logger)
        {
            _periodDataSourceConfigService = periodDataSourceConfigService;
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<ReportPeriodDto>> FilterAsync(PagingDto paging, ReportPeriodFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");

            var query = _reportPeriodRepository.Query();
            if (!filterDto.Type.IsNullOrWhiteSpace())
                query = query.Where(x => x.Type == filterDto.Type);
            if (filterDto.Year != null)
                query = query.Where(x => x.Year == filterDto.Year);
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, o => o.Name);
            if (!filterDto.BPCVersion.IsNullOrWhiteSpace())
                query = query.Where(x => x.BPCVersion == filterDto.BPCVersion);

            var total = await query.CountAsync();
            var reportPeriods = await query.OrderBy(o => o.Year).ThenBy(o => o.Month).PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<ReportPeriodDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<ReportPeriodDto[]>(reportPeriods),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<bool> ChangeActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(dto.Id);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var status = (reportPeriod.Status == PeriodStatus.InActive.ToString() || reportPeriod.Status == PeriodStatus.Closed.ToString()) ? PeriodStatus.Active.ToString() : PeriodStatus.Closed.ToString();
            var reportDs = new List<PeriodDataSourceConfig>();
            bool isSuccess = false;
            var bpcVersion = reportPeriod.BPCVersion;
            bool existData = await _reportdsRepository.Query(x => x.ReportPeriodId == reportPeriod.Id).AnyAsync();
            if (reportPeriod.Type == PeriodType.Month.ToString() && status == PeriodStatus.Active.ToString())
            {
                var periodDate = new DateTime(reportPeriod.Year, reportPeriod.Month ?? 1, 1);
                var prePeriodDate = periodDate.AddMonths(-1);
                var prePeriod = await _reportPeriodRepository.Query(x => x.Year == prePeriodDate.Year && x.Month == prePeriodDate.Month)
                                                             .FirstOrDefaultAsync();
                if (prePeriod != null && existData == false)
                {
                    var prePeriodDs = await _reportdsRepository.Query(x => x.ReportPeriodId == prePeriod.Id).ToListAsync();
                    var toPeriodDate = new DateTime(reportPeriod.Year + 3, reportPeriod.Month ?? 1, 1);
                    var yearOfRanges = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);
                    yearOfRanges.ForEach(year =>
                    {
                        var preConfig = prePeriodDs.FirstOrDefault(x => x.Year == year);
                        reportDs.Add(new PeriodDataSourceConfig()
                        {
                            Year = year,
                            Version = preConfig?.Version,
                            ReportDate = preConfig?.ReportDate,
                            SourceType = preConfig?.SourceType,
                            ReportPeriodId = reportPeriod.Id
                        });
                    });
                }
                if (reportPeriod.BPCVersion.IsNullOrWhiteSpace())
                    bpcVersion = prePeriod?.BPCVersion;
            }
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _reportPeriodRepository.Query(x => x.Id == dto.Id)
                                                  .ExecuteUpdateAsync(p =>
                                                     p.SetProperty(x => x.Status, x => status)
                                                      .SetProperty(x => x.BPCVersion, x => bpcVersion)
                                                      .SetProperty(x => x.ModifiedAt, x => DateTime.UtcNow)
                                                      .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ChangeActivityAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            _logger.LogInformation("End: ChangeActivityAsync");
            return isSuccess;
        }

        public async Task<bool> ChangeKHTCActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(dto.Id);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var status = (reportPeriod.FinancialPlanStatus == PeriodStatus.InActive.ToString() || reportPeriod.FinancialPlanStatus == PeriodStatus.Closed.ToString()) ? PeriodStatus.Active.ToString() : PeriodStatus.Closed.ToString();
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _reportPeriodRepository.Query(x => x.Id == dto.Id)
                                                 .ExecuteUpdateAsync(p =>
                                                    p.SetProperty(x => x.FinancialPlanStatus, x => status)
                                                     .SetProperty(x => x.ModifiedAt, x => DateTime.UtcNow)
                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ChangeKHTCActivityAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            _logger.LogInformation("End: ChangeKHTCActivityAsync");
            return isSuccess;
        }

        public async Task<bool> ChangeBPCVersionAsync(ReportPeriodBPCVersionUpdateDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(dto.Id);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _reportPeriodRepository.Query(x => x.Id == dto.Id)
                                                 .ExecuteUpdateAsync(p =>
                                                    p.SetProperty(x => x.BPCVersion, dto.BPCVersion)
                                                     .SetProperty(x => x.ModifiedAt, x => DateTime.UtcNow)
                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ChangeBPCVersionAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public async Task<bool> ChangeBCQTVHActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeBCQTVHActivityAsync");
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(dto.Id);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var status = (reportPeriod.OperationalManagementStatus == PeriodStatus.InActive.ToString() || reportPeriod.OperationalManagementStatus == PeriodStatus.Closed.ToString()) ? PeriodStatus.Active.ToString() : PeriodStatus.Closed.ToString();
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _reportPeriodRepository.Query(x => x.Id == dto.Id)
                                                 .ExecuteUpdateAsync(p =>
                                                    p.SetProperty(x => x.OperationalManagementStatus, x => status)
                                                     .SetProperty(x => x.ModifiedAt, x => DateTime.UtcNow)
                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ChangeBCQTVHActivityAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            _logger.LogInformation("End: ChangeBCQTVHActivityAsync");
            return isSuccess;
        }
        public async Task<bool> ChangeUKQKDActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeUKQKDActivityAsync");
            var reportPeriod = await _reportPeriodRepository.FindByIdAsync(dto.Id);
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var status = (reportPeriod.EstimateBusinessResultStatus == PeriodStatus.InActive.ToString() || reportPeriod.EstimateBusinessResultStatus == PeriodStatus.Closed.ToString()) ? PeriodStatus.Active.ToString() : PeriodStatus.Closed.ToString();
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _reportPeriodRepository.Query(x => x.Id == dto.Id)
                                                 .ExecuteUpdateAsync(p =>
                                                    p.SetProperty(x => x.EstimateBusinessResultStatus, x => status)
                                                     .SetProperty(x => x.ModifiedAt, x => DateTime.UtcNow)
                                                     .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ChangeUKQKDActivityAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            _logger.LogInformation("End: ChangeUKQKDActivityAsync");
            return isSuccess;
        }

    }
}
