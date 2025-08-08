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
		public Task<bool> CreateAsync(SystemCreateDto dto)
		{
			throw new NotImplementedException();
		}

		public Task<SystemDto> GetAsync(Guid id)
		{
			throw new NotImplementedException();
		}
	}
}
