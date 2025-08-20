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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Services.Implementations
{
    public class LogService : ILogService
    {
        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;
        private readonly IMapper _mapper;

        private readonly ILogger<LogService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<Log> _LogsRepository => _authenUnitOfWork.GetRepository<Log>();

        public LogService(
            IUnitOfWork<AuthDbContext> authenUnitOfWork,
            IMapper mapper,
            IMenoryCacheManager menoryCacheManager,
            IApiSession currentSession,
            ILogger<LogService> logger)
        {
            _authenUnitOfWork = authenUnitOfWork;
            _mapper = mapper;
            _logger = logger;
            _menoryCacheManager = menoryCacheManager;
            _currentSession = currentSession;
        }

        public async Task<bool> DeleteAllAsync()
        {
            _logger.LogInformation("Begin: DeleteAllAsync");
            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _authenUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _LogsRepository.Query()
                                        .ExecuteUpdate(p => p.SetProperty(x => x.IsDeleted, x => true));

                    isSuccess = await _authenUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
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
            var log = await _LogsRepository.FindByIdAsync(dto.Id);
            if (log == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _LogsRepository.DeleteAsync(log);

            _logger.LogInformation("End: DeleteAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<IPagedResult<LogDto>> FilterAsync(PagingDto pagingDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _LogsRepository.Query(o => o.IsDeleted == false);

            var total = await query.CountAsync();
            var logs = await query.OrderBy(x => x.CreatedAt)
                                       .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                       .ToArrayAsync();

            var result = new PagedResult<LogDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<LogDto[]>(logs),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<LogDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var log = await _LogsRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (log == null)
            {
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<LogDto>(log);
        }

        public async Task<bool> CreateAsync(LogCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var log = _mapper.Map<Log>(dto);
            log.Id = Guid.NewGuid();
            await _LogsRepository.InsertAsync(log);
            _logger.LogInformation("End: CreateAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(LogUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var log = await _LogsRepository.FindByIdAsync(dto.Id);
            if (log == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);
            log = _mapper.Map(dto, log);
            await _LogsRepository.UpdateAsync(log);
            _logger.LogInformation("End: UpdateAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }
    }
}
