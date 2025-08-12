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
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Identity;
using IERP.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IERP.Application.Services.Implementations
{
    public class MdTitleService : IMdTitleService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<MdTitle> _mdTitleRepository => _coreUnitOfWork.GetRepository<MdTitle>();

        public MdTitleService(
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

        public async Task<IPagedResult<MdTitleDto>> FilterAsync(PagingDto paging, MdTitleFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _mdTitleRepository.Query()
                                           .SearchByFields(filterDto.SearchKey)
                                           .OrderBy(x => x.Name);

            var total = await query.CountAsync();
            var questions = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<MdTitleDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<MdTitleDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<bool> CreateAsync(MdTitleCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var mdTitle = _mapper.Map<MdTitle>(dto);
            mdTitle.Id = Guid.NewGuid();
            var existingCompany = await _mdTitleRepository.Query(o => o.Name == mdTitle.Name).FirstOrDefaultAsync();
            if (existingCompany != null)
                throw new BusinessException($"Company with Code = {dto.Name} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

            int count = await _mdTitleRepository.CountAsync();
            await _mdTitleRepository.InsertAsync(mdTitle);
            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var company = await _mdTitleRepository.FindByIdAsync(dto.Id);
            if (company == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _mdTitleRepository.DeleteAsync(company);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<MdTitleDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _mdTitleRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<MdTitleDto>(rating);
        }

        public async Task<bool> UpdateAsync(MdTitleUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var question = await _mdTitleRepository.FindByIdAsync(dto.Id);
            if (question == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            question = _mapper.Map(dto, question);
            await _mdTitleRepository.UpdateAsync(question);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
