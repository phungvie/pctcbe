using AutoMapper;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces.Common;
using IERP.Application.Interfaces.Internal;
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
	public class SystemService : ISystemService
	{
		private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;
		
		private readonly IMapper _mapper;
		private readonly ILogger<SystemService> _logger;

		private readonly IMenoryCacheManager _menoryCacheManager;
		
		private readonly IApiSession _currentSession;
		
		private IRepository<SystemEntity> _systemRepository;

		public SystemService(
			IUnitOfWork<CoreDbContext> coreUnitOfWork,
			IMapper mapper,
			IMenoryCacheManager menoryCacheManager,
			IApiSession currentSession,
			ILogger<SystemService> logger)
			IApiSession currentSession)
		{
			_coreUnitOfWork = coreUnitOfWork;
			_mapper = mapper;
			_logger = logger;
			_menoryCacheManager = menoryCacheManager;
			_currentSession = currentSession;
			_systemRepository = _coreUnitOfWork.GetRepository<SystemEntity>();
		}

		public async Task<bool> CreateAsync(SystemCreateDto dto)
		{
			_logger.LogInformation("Begin: CreateAsync");
			var system = _mapper.Map<SystemEntity>(dto);
			system.Id = Guid.NewGuid();
			var existingSystem = await _systemRepository.Query(o => o.Code == system.Code).FirstOrDefaultAsync();
			if (existingSystem != null)
				throw new BusinessException($"Company with Code = {dto.Code} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

			int count = await _systemRepository.CountAsync();
			await _systemRepository.InsertAsync(system);
			_logger.LogInformation("End: CreateAsync");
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
					_systemRepository.Query()
										.ExecuteUpdate(p => p.SetProperty(x => x.IsDeleted, x => true));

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

		public async Task<bool> DeleteAsync(EntityDto dto)
		{
			_logger.LogInformation("Begin: DeleteAsync");
			var system = await _systemRepository.FindByIdAsync(dto.Id);
			if (system == null)
				throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

			await _systemRepository.DeleteAsync(system);

			_logger.LogInformation("End: DeleteAsync");
			return (await _coreUnitOfWork.CompleteAsync()) > 0;
		}

		public async Task<IPagedResult<SystemDto>> FilterAsync(PagingDto paging)
		{
			var query = _systemRepository.Query(o => o.IsDeleted == false)
									   .OrderByDescending(o => o.Name);

			var total = await query.CountAsync();
			var systems = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
			var result = new PagedResult<SystemDto>
			{
				PageIndex = paging.PageNumber,
				PageSize = paging.PageSize,
				TotalCount = total,
				Items = _mapper.Map<SystemDto[]>(systems),
				TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
			};
			return result;
		}

		public async Task<SystemDto> GetAsync(Guid id)
		{
			_logger.LogInformation("Begin: GetAsync");
			var system = await _systemRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
			if (system == null)
			{
				throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);
			}
			_logger.LogInformation("End: GetAsync");
			return _mapper.Map<SystemDto>(system);
		}

		public async Task<bool> UpdateAsync(SystemUpdateDto dto)
		{
			_logger.LogInformation("Begin: UpdateAsync");
			var system = await _systemRepository.FindByIdAsync(dto.Id);
			if (system == null)
				throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

			var existingSystem = await _systemRepository.Query(o => o.Code == dto.Code.Trim() && o.Id != system.Id).FirstOrDefaultAsync();
			if (existingSystem != null)
				throw new BusinessException($"Company with Code = {dto.Code} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

			system = _mapper.Map(dto, system);
			await _systemRepository.UpdateAsync(system);
			_logger.LogInformation("End: UpdateAsync");
			return (await _coreUnitOfWork.CompleteAsync()) > 0;
		}
	}
}
