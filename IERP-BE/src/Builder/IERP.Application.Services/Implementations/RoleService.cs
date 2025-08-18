using AutoMapper;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Models.Identity;
using IERP.Common.Runtime.Session;
using IERP.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IERP.Application.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<Role> _RoleRepository => _coreUnitOfWork.GetRepository<Role>();

        public RoleService(
         IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IMapper mapper,
            IApiSession currentSession,
            IMenoryCacheManager menoryCacheManager,
            ILogger<QuestionService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentSession;
            _mapper = mapper;
            _logger = logger;
            _menoryCacheManager = menoryCacheManager;
        }

        public async Task<IPagedResult<RoleDto>> FilterAsync(PagingDto paging, RoleFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _RoleRepository.Query()
                                           .SearchByFields(filterDto.SearchKey)
                                           .OrderBy(x => x.Name);

            var total = await query.CountAsync();
            var questions = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<RoleDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<RoleDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<bool> CreateAsync(RoleCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var Role = _mapper.Map<Role>(dto);
            Role.Id = Guid.NewGuid();
            var existingCompany = await _RoleRepository.Query(o => o.Name == Role.Name).FirstOrDefaultAsync();
            if (existingCompany != null)
                throw new BusinessException($"Company with Code = {dto.Name} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

            int count = await _RoleRepository.CountAsync();
            await _RoleRepository.InsertAsync(Role);
            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var company = await _RoleRepository.FindByIdAsync(dto.Id);
            if (company == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _RoleRepository.DeleteAsync(company);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<RoleDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _RoleRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<RoleDto>(rating);
        }

        public async Task<bool> UpdateAsync(RoleUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var question = await _RoleRepository.FindByIdAsync(dto.Id);
            if (question == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            question = _mapper.Map(dto, question);
            await _RoleRepository.UpdateAsync(question);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
