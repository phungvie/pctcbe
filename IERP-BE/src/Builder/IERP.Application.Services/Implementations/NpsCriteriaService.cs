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
    public class NpsCriteriaService : INpsCriteriaService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<NpsCriteriaService> _logger;


        private IRepository<NpsCriteria> _npsCriteriaRepository => _coreUnitOfWork.GetRepository<NpsCriteria>();

        public NpsCriteriaService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<NpsCriteriaService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<NpsCriteriaDto>> FilterAsync(PagingDto paging, NpsCriteriaFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _npsCriteriaRepository.Query(o => (filterDto.Status == null || o.Status == filterDto.Status))
                                        .SearchByFields(filterDto.SearchKey, o => o.Name, o => o.Color)
                                        .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var reportPeriods = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<NpsCriteriaDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<NpsCriteriaDto[]>(reportPeriods),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<NpsCriteriaDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _npsCriteriaRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<NpsCriteriaDto>(rating);
        }

        public async Task<bool> CreateAsync(NpsCriteriaCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            if (dto.Status != NpsCriteriaStatus.New.ToString() && dto.Status != NpsCriteriaStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var npsCriteria = _mapper.Map<NpsCriteria>(dto);

            await _npsCriteriaRepository.InsertAsync(npsCriteria);

            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(NpsCriteriaUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var npsCriteria = await _npsCriteriaRepository.FindByIdAsync(dto.Id);
            if (npsCriteria == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (npsCriteria.Status != NpsCriteriaStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            npsCriteria = _mapper.Map(dto, npsCriteria);
            await _npsCriteriaRepository.UpdateAsync(npsCriteria);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> CompleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: CompleteAsync");
            var npsCriteria = await _npsCriteriaRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (npsCriteria == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (npsCriteria.Status != NpsCriteriaStatus.New.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            npsCriteria.Status = NpsCriteriaStatus.Completed.ToString();

            await _npsCriteriaRepository.UpdateAsync(npsCriteria);

            _logger.LogInformation("End: CompleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ChangeActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var npsCriteria = await _npsCriteriaRepository.FindByIdAsync(dto.Id);
            if (npsCriteria == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (npsCriteria.Status != NpsCriteriaStatus.Completed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            npsCriteria.IsActive = !(npsCriteria.IsActive ?? false);
            await _npsCriteriaRepository.UpdateAsync(npsCriteria);

            _logger.LogInformation("End: ChangeActivityAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var npsCriteria = await _npsCriteriaRepository.FindByIdAsync(dto.Id);
            if (npsCriteria == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (npsCriteria.Status != NpsCriteriaStatus.New.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            await _npsCriteriaRepository.DeleteAsync(npsCriteria);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
