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
    public class RatingPointService : IRatingPointService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<RatingPointService> _logger;

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<RatingPoint> _ratingPointRepository => _coreUnitOfWork.GetRepository<RatingPoint>();

        public RatingPointService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<RatingPointService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<RatingPointDto>> FilterAsync(PagingDto paging, RatingPointFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _ratingPointRepository.Query(o => (filterDto.Type == null || o.Type == filterDto.Type)
                                                        && (filterDto.Status == null || o.Status == filterDto.Status))
                                       .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var reportPeriods = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<RatingPointDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<RatingPointDto[]>(reportPeriods),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<RatingPointDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _ratingPointRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<RatingPointDto>(rating);
        }

        public async Task<bool> CreateAsync(RatingPointCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            if (dto.Status != RatingStatus.New.ToString() && dto.Status != RatingStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var rating = _mapper.Map<RatingPoint>(dto);
            await ValidateRate(rating);

            await _ratingPointRepository.InsertAsync(rating);

            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(RatingPointUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var rating = await _ratingPointRepository.FindByIdAsync(dto.Id);
            if (rating == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (rating.Status != RatingStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            rating = _mapper.Map(dto, rating);
            await ValidateRate(rating);
            await _ratingPointRepository.UpdateAsync(rating);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        private async Task<bool> ValidateRate(RatingPoint rating)
        {
            if (rating.Rate > 20 || rating.Rate <= 0)
                throw new BusinessException("Invalid rate", AppErrorCode.INVALID_RATING_POINT_RATE);

            var ratings = await _ratingPointRepository.Query(x => x.Rate == rating.Rate && x.Id != rating.Id).ToArrayAsync();
            if (ratings?.Length > 0)
                throw new BusinessException("Dulicate rate", AppErrorCode.DUPLICATE_RATING_POINT_RATE);

            return true;
        }

        public async Task<bool> CompleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: CompleteAsync");
            var rating = await _ratingPointRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (rating.Status != RatingStatus.New.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            rating.Status = RatingStatus.Completed.ToString();

            await _ratingPointRepository.UpdateAsync(rating);

            _logger.LogInformation("End: CompleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ChangeActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var main = await _ratingPointRepository.FindByIdAsync(dto.Id);
            if (main == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (main.Status != RatingStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            main.IsActive = !(main.IsActive ?? false);
            await _ratingPointRepository.UpdateAsync(main);

            _logger.LogInformation("End: ChangeActivityAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var main = await _ratingPointRepository.FindByIdAsync(dto.Id);
            if (main == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (main.Status != RatingStatus.New.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            await _ratingPointRepository.DeleteAsync(main);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
