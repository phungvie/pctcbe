using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;

namespace IERP.Services.Implementations
{
    public class IndustryQuitRatioService : IIndustryQuitRatioService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<IndustryQuitRatioService> _logger;

        private IRepository<IndustryQuitRatio> _industryQuitRatioRepository => _coreUnitOfWork.GetRepository<IndustryQuitRatio>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        public IndustryQuitRatioService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<IndustryQuitRatioService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<IndustryQuitRatioDto>> FilterAsync(PagingDto paging, IndustryQuitRatioFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _industryQuitRatioRepository.Query().Include(x => x.ReportPeriod).Where(x => filterDto.Year == null || x.ReportPeriod.Year == filterDto.Year).OrderBy(o => o.ReportPeriod.Month);
            var total = await query.CountAsync();
            var questions = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<IndustryQuitRatioDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<IndustryQuitRatioDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<IndustryQuitRatioDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var industryQuitRatio = await _industryQuitRatioRepository.Query(o => o.Id == id).Include(x => x.ReportPeriod).FirstOrDefaultAsync();
            if (industryQuitRatio == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<IndustryQuitRatioDto>(industryQuitRatio);
        }

        public async Task<bool> UpdateAsync(IndustryQuitRatioUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var industryQuitRatio = await _industryQuitRatioRepository.Query(o => o.Id == dto.Id).Include(x => x.ReportPeriod).FirstOrDefaultAsync();
            if (industryQuitRatio == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (industryQuitRatio?.ReportPeriod?.Status != PeriodStatus.Active.ToString())
                throw new BusinessException($"Invalid period status", AppErrorCode.INVALID_PERIOD_STATUS);

            industryQuitRatio = _mapper.Map(dto, industryQuitRatio);
            await _industryQuitRatioRepository.UpdateAsync(industryQuitRatio);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> GenerationAsync(int year)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var query = _industryQuitRatioRepository.Query()
                                                    .Include(x => x.ReportPeriod)
                                                    .Where(x => x.ReportPeriod.Year <= year)
                                                    .OrderByDescending(o => o.ReportPeriod.Year)
                                                    .ThenBy(o => o.ReportPeriod.Month);

            var industryQuitRatioNews = await query.Where(x => x.ReportPeriod.Year == year).ToArrayAsync();

            var industryQuitRatioOld = await query.FirstOrDefaultAsync(x => x.ReportPeriod.Year <= year && x.Ratio != null);
            if (industryQuitRatioOld == null)
                throw new BusinessException("Not found industry quit ratio old", AppErrorCode.NOT_FOUND_INDUSTRY_QUIT_RATIO_OLD);

            var industryQuitRatioOlds = await query.Where(x => x.ReportPeriod.Year == industryQuitRatioOld.ReportPeriod.Year)
                                                .ToArrayAsync();

            industryQuitRatioOlds.All(o =>
            {
                var industryQuitRatioNew = industryQuitRatioNews.FirstOrDefault(x => x.ReportPeriod.Month == o.ReportPeriod.Month);
                if (industryQuitRatioNew != null)
                    industryQuitRatioNew.Ratio = o.Ratio ?? 0;

                return true;
            });
            await _industryQuitRatioRepository.BulkUpdateAsync(industryQuitRatioNews);
            _logger.LogInformation("End: UpdateAsync");
            return true;
        }
    }
}
