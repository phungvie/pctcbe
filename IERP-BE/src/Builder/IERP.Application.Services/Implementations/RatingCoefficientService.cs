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
using IERP.Core.Entities.Main;

namespace IERP.Services.Implementations
{
    public class RatingCoefficientService : IRatingCoefficientService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<RatingCoefficientService> _logger;

        private IRepository<TQ01Detail> _ratingCoefficientRepository => _coreUnitOfWork.GetRepository<TQ01Detail>();

        public RatingCoefficientService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<RatingCoefficientService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<RatingCoefficientDto>> FilterAsync(PagingDto paging)
        {
            var query = _ratingCoefficientRepository.Query(o => o.IsDeleted == false)
                                       .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var ratingCoefficients = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<RatingCoefficientDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<RatingCoefficientDto[]>(ratingCoefficients),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };
            return result;
        }

        public async Task<RatingCoefficientDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var ratingCoefficient = await _ratingCoefficientRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (ratingCoefficient == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<RatingCoefficientDto>(ratingCoefficient);
        }

        public async Task<bool> CreateAsync(RatingCoefficientCreateDto dto)
        {
            var ratingCoefficient = _mapper.Map<TQ01Detail>(dto);
            await _ratingCoefficientRepository.InsertAsync(ratingCoefficient);
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(RatingCoefficientUpdateDto dto)
        {
            var ratingCoefficient = await _ratingCoefficientRepository.FindByIdAsync(dto.Id);
            if (ratingCoefficient == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            ratingCoefficient = _mapper.Map(dto, ratingCoefficient);
            await _ratingCoefficientRepository.UpdateAsync(ratingCoefficient);

            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            var ratingCoefficient = await _ratingCoefficientRepository.FindByIdAsync(dto.Id);
            if (ratingCoefficient == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _ratingCoefficientRepository.DeleteAsync(ratingCoefficient);

            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
