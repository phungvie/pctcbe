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
using IERP.Common.Models.Common;
using IERP.Common.Runtime.Session;
using IERP.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace IERP.Application.Services.Implementations
{
    public class DivisionService : IDivisionService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;
        private IRepository<Division> _divisionsRepository => _coreUnitOfWork.GetRepository<Division>();

        private IRepository<Department> _departmentsRepository => _coreUnitOfWork.GetRepository<Department>();

        public DivisionService(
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

        public async Task<IPagedResult<DivisionDto>> FilterAsync(PagingDto pagingDto, DivisionFilterDto filterdto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _divisionsRepository.Query();
            if (!filterdto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterdto.SearchKey, o => o.Code, o => o.Name);

            query = query.Include(o => o.Department);

            var total = await query.CountAsync();
            var divisions = await query.OrderBy(x => x.Code)
                                       .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                       .ToArrayAsync();

            var result = new PagedResult<DivisionDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<DivisionDto[]>(divisions),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<DivisionDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var division = await _divisionsRepository.Query(o => o.Id == id).Include(o => o.Department).FirstOrDefaultAsync();
            if (division == null)
            {
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<DivisionDto>(division);
        }

        public async Task<bool> CreateAsync(DivisionCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");

            var division = _mapper.Map<Division>(dto);
            division.Id = Guid.NewGuid();
            var existingDivision = await _divisionsRepository.Query(o => o.Code == division.Code).FirstOrDefaultAsync();
            if (existingDivision != null)
                throw new BusinessException($"Division with Code = {dto.Code} already exists", AppErrorCode.DIVISION_ALREADY_EXISTS);

            int count = await _divisionsRepository.CountAsync();
            division.SortOrder = count + 1;
            await _divisionsRepository.InsertAsync(division);
            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(DivisionUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync"); 

            var department = await _departmentsRepository.FindByIdAsync(dto.DepartmentId);
            if (department == null)
                throw new BusinessException($"Department with id = {dto.DepartmentId} not found", AppErrorCode.OBJECT_NOT_FOUND);


            var division = await _divisionsRepository.FindByIdAsync(dto.Id);
            if (division == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var existingDivision = await _divisionsRepository.Query(o => o.Code == dto.Code.Trim() && o.Id != division.Id).FirstOrDefaultAsync();
            if (existingDivision != null)
                throw new BusinessException($"Department with Code = {dto.Code} already exists", AppErrorCode.DIVISION_ALREADY_EXISTS);

            division = _mapper.Map(dto, division);
            await _divisionsRepository.UpdateAsync(division);
            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var division = await _divisionsRepository.FindByIdAsync(dto.Id);
            if (division == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _divisionsRepository.DeleteAsync(division);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAllAsync()
        {
            _logger.LogInformation("Begin: DeleteAllAsync");
            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _divisionsRepository.Query()
                                        .ExecuteUpdate(p => p.SetProperty(x => x.IsDeleted, x => true)
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: DeleteAllAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

    }
}
