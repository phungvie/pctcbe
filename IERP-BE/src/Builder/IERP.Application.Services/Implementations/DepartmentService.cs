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
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;
        private IRepository<Department> _departmentsRepository => _coreUnitOfWork.GetRepository<Department>();

        private IRepository<Company> _companiesRepository => _coreUnitOfWork.GetRepository<Company>();

        private IRepository<Division> _divisionsRepository => _coreUnitOfWork.GetRepository<Division>();

        public DepartmentService(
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

        public async Task<IPagedResult<DepartmentDto>> FilterAsync(PagingDto pagingDto, DepartmentFilterDto filterdto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _departmentsRepository.Query();
            if (!filterdto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterdto.SearchKey, o => o.Code, o => o.Name);

            query = query.Include(o => o.Company);

            var total = await query.CountAsync();
            var departments = await query.OrderBy(x => x.Code)
                                       .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                       .ToArrayAsync();

            var result = new PagedResult<DepartmentDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<DepartmentDto[]>(departments),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<DepartmentDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var department = await _departmentsRepository.Query(o => o.Id == id).Include(o => o.Company).FirstOrDefaultAsync();
            if (department == null)
            {
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task<bool> CreateAsync(DepartmentCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");

            var department = _mapper.Map<Department>(dto);
            department.Id = Guid.NewGuid();
            var existingDerpartment = await _departmentsRepository.Query(o => o.Code == department.Code).FirstOrDefaultAsync();
            if (existingDerpartment != null)
                throw new BusinessException($"Department with Code = {dto.Code} already exists", AppErrorCode.DEPARTMENT_ALREADY_EXISTS);

            int count = await _departmentsRepository.CountAsync();
            department.SortOrder = count + 1;
            await _departmentsRepository.InsertAsync(department);
            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(DepartmentUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync"); 

            var department = await _departmentsRepository.FindByIdAsync(dto.Id);
            if (department == null)
                throw new BusinessException($"Department with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);


            var company = await _companiesRepository.FindByIdAsync(dto.CompanyId);
            if (company == null)
                throw new BusinessException($"Object with id = {dto.CompanyId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var existingDepartment = await _departmentsRepository.Query(o => o.Code == dto.Code.Trim() && o.Id != department.Id).FirstOrDefaultAsync();
            if (existingDepartment != null)
                throw new BusinessException($"Department with Code = {dto.Code} already exists", AppErrorCode.DEPARTMENT_ALREADY_EXISTS);

            department = _mapper.Map(dto, department);
            await _departmentsRepository.UpdateAsync(department);
            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var department = await _departmentsRepository.FindByIdAsync(dto.Id);
            if (department == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            // Kiem tra co ban ghi division nao thuoc department dang hoat dong khong
            var checkDivision = await _divisionsRepository.Query().AnyAsync(d => d.DepartmentId == department.Id && !d.IsDeleted);
            if (checkDivision)
                throw new BusinessException($"At least 1 record division is active", AppErrorCode.ONE_RECORE_IS_ACTIVE);

            await _departmentsRepository.DeleteAsync(department);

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
                    _departmentsRepository.Query()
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
