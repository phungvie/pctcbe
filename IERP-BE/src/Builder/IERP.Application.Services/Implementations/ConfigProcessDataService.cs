using AutoMapper;
using Common.Extensions;
using Dapper;
using Humanizer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Models.Common;
using IERP.Common.Models.Identity;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Core.Entities.Main;
using IERP.Identity.Entities.Identity;
using IERP.Services.Implementations;

namespace IERP.Application.Services.Implementations
{
    public class ConfigProcessDataService : IConfigProcessDataService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<AuthDbContext> _authUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<ConfigProcessDataService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<AppUser> _appUserRepository => _authUnitOfWork.GetRepository<AppUser>();

        private IRepository<ShortAppUser> _shortAppUserRepository => _coreUnitOfWork.GetRepository<ShortAppUser>();

        private IRepository<ExecuteSPHistory> _executeSPHistoryRepository => _coreUnitOfWork.GetRepository<ExecuteSPHistory>();

        private IRepository<DataWarehouse> _sqlServerConfigRepository => _coreUnitOfWork.GetRepository<DataWarehouse>();

        private IRepository<ConfigProcessData> _configProcessDataRepository => _coreUnitOfWork.GetRepository<ConfigProcessData>();

        private IRepository<ConfigProcessDataPer> _configProcessDataPerRepository => _coreUnitOfWork.GetRepository<ConfigProcessDataPer>();

        private IRepository<ConfigProcessDataSPParam> _configProcessDataSPParamRepository => _coreUnitOfWork.GetRepository<ConfigProcessDataSPParam>();

        public ConfigProcessDataService(
           IUnitOfWork<CoreDbContext> coreUnitOfWork,
           IUnitOfWork<AuthDbContext> authUnitOfWork,
           IMapper mapper,
           IMenoryCacheManager menoryCacheManager,
           IApiSession currentSession,
           ILogger<ConfigProcessDataService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _authUnitOfWork = authUnitOfWork;
            _mapper = mapper;
            _logger = logger;
            _currentSession = currentSession;
            _menoryCacheManager = menoryCacheManager;
        }

        public async Task<IPagedResult<ConfigProcessDataResultDto>> FilterAsync(PagingDto pagingDto, ConfigProcessDataFilterDto filterDto)
        {
            var query = _configProcessDataRepository.Query();
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, x => x.ButtonName, x => x.ActionName, x => x.StoredProcedureName);

            var totalRows = await query.CountAsync();
            var results = await query.OrderBy(x => x.ActionName)
                                     .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                     .Include(x => x.ConfigProcessDataPers)
                                        .ThenInclude(x => x.UserGroup)
                                     .ToArrayAsync();

            var pageRes = new PagedResult<ConfigProcessDataResultDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = totalRows,
                Items = _mapper.Map<ConfigProcessDataResultDto[]>(results),
                TotalPages = (int)Math.Ceiling(totalRows / (double)pagingDto.PageSize)
            };
            return pageRes;
        }

        public async Task<ConfigProcessDataDto> GetAsync(Guid id)
        {
            var isExsitConfig = await _configProcessDataRepository.Query(x => x.Id == id).AnyAsync();
            if (!isExsitConfig)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var config = await _configProcessDataRepository.Query(x => x.Id == id)
                                                           .Include(x => x.ConfigProcessDataPers)
                                                            .ThenInclude(x => x.UserGroup)
                                                           .Include(x => x.ConfigProcessDataSPParams)
                                                           .FirstOrDefaultAsync();
            return _mapper.Map<ConfigProcessDataDto>(config);
        }

        public async Task<bool> CreateAsync(ConfigProcessDataCreateDto dto)
        {
            var config = _mapper.Map<ConfigProcessData>(dto);
            var isExsitName = await _configProcessDataRepository.Query(x => x.ActionName == config.ActionName).AnyAsync();
            if (isExsitName)
                throw new BusinessException($"ActionName already exists!", AppErrorCode.ACTION_NAME_ALREADY_EXISTS);

            //if (!(dto.UserGroupIds?.Any() ?? false))
            //    throw new BusinessException($"Permission Group cannot empty data!", AppErrorCode.PERMISSTION_GROUP_EMPTY);

            var spParams = _mapper.Map<List<ConfigProcessDataSPParam>>(dto.ConfigProcessDataSPParams);
            var permissions = new List<ConfigProcessDataPer>();
            dto.UserGroupIds?.ForEach(ugId =>
            {
                permissions.Add(new ConfigProcessDataPer()
                {
                    UserGroupId = ugId,
                });
            });
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _configProcessDataRepository.InsertAsync(config);
                    await _configProcessDataPerRepository.BulkInsertAsync(
                        permissions,
                        new Dictionary<string, object>()
                        {
                            { nameof(ConfigProcessDataPer.ConfigProcessDataId), config.Id },
                        });
                    await _configProcessDataSPParamRepository.BulkInsertAsync(
                        spParams,
                        new Dictionary<string, object>()
                        {
                            { nameof(ConfigProcessDataSPParam.ConfigProcessDataId), config.Id },
                        });
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ImportAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public async Task<bool> UpdateAsync(ConfigProcessDataUpdateDto dto)
        {
            var config = await _configProcessDataRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (config == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            config = _mapper.Map(dto, config);
            var isExsitName = await _configProcessDataRepository.Query(x => x.Id != config.Id && x.ActionName == config.ActionName).AnyAsync();
            if (isExsitName)
                throw new BusinessException($"ActionName already exists!", AppErrorCode.ACTION_NAME_ALREADY_EXISTS);

            var permissions = new List<ConfigProcessDataPer>();
            dto.UserGroupIds?.ForEach(ugId =>
            {
                permissions.Add(new ConfigProcessDataPer()
                {
                    UserGroupId = ugId,
                });
            });
            var currentItemList = _mapper.Map<ConfigProcessDataSPParam[]>(dto.ConfigProcessDataSPParams);
            var oldItems = await _configProcessDataSPParamRepository.Query(x => x.ConfigProcessDataId == config.Id).ToListAsync();
            var oldIds = oldItems.Select(o => o.Id)?.ToList();
            var currentIds = currentItemList.Where(o => o.Id != Guid.Empty).Select(o => o.Id)?.ToList();
            var newList = currentItemList.Where(o => o.Id == Guid.Empty)?.ToList();
            var modifiedList = new List<ConfigProcessDataSPParam>();
            oldItems?.Where(o => currentIds.Contains(o.Id)).ForEach(item =>
            {
                item = _mapper.Map(dto.ConfigProcessDataSPParams.FirstOrDefault(s => s.Id == item.Id), item);
                modifiedList.Add(item);
            });
            oldItems?.Where(o => !currentIds.Contains(o.Id)).ForEach(o =>
            {
                o.IsDeleted = true;
                modifiedList.Add(o);
            });
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _configProcessDataRepository.UpdateAsync(config);
                    await _configProcessDataPerRepository.Query(x => x.ConfigProcessDataId == config.Id)
                                                         .ExecuteDeleteAsync();

                    await _configProcessDataPerRepository.BulkInsertAsync(
                        permissions,
                        new Dictionary<string, object>()
                        {
                            { nameof(ConfigProcessDataPer.ConfigProcessDataId), config.Id },
                        });
                    await _configProcessDataSPParamRepository.BulkInsertAsync(
                       newList,
                       propertiesToUpdate: new Dictionary<string, object>()
                       {
                            { nameof(ConfigProcessDataSPParam.ConfigProcessDataId), config.Id },
                       });
                    await _configProcessDataSPParamRepository.BulkUpdateAsync(modifiedList);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ImportAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            var config = await _configProcessDataRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (config == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _configProcessDataRepository.DeleteAsync(config);

                    await _configProcessDataPerRepository.Query(x => x.ConfigProcessDataId == config.Id)
                                                         .ExecuteDeleteAsync();

                    await _configProcessDataSPParamRepository.Query(x => x.ConfigProcessDataId == config.Id)
                                                        .ExecuteDeleteAsync();

                    await _configProcessDataSPParamRepository.Query(x => x.ConfigProcessDataId == config.Id)
                                                             .ExecuteUpdateAsync(p => p.SetProperty(x => x.IsDeleted, x => true)
                                                                .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                                .SetProperty(x => x.ModifiedAt, x => DateTime.Now));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: DeleteAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public async Task<SPParamExecuteResDto> ExecuteAsync(Guid id, ConfigProcessDataSPParamExecuteDto[] dtos)
        {
            var sqlConfig = await _sqlServerConfigRepository.Query().FirstOrDefaultAsync();
            if (sqlConfig == null)
                throw new BusinessException($"DataWarehouse config not found", AppErrorCode.DATAWAREHOUSE_CONFIG_NOT_FOUND);

            var config = await _configProcessDataRepository.Query(x => x.Id == id).Include(x => x.ConfigProcessDataPers).FirstOrDefaultAsync();
            if (config == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (config.ConfigProcessDataPers.Any())
            {
                var userId = _currentSession.UserId;
                if (userId == null || (userId.HasValue && userId.Value == Guid.Empty))
                    throw new AuthenticationException("User not login to system");

                var user = await _appUserRepository.Query(x => x.Id == userId).Include(x => x.UserGroup).FirstOrDefaultAsync();
                if (user == null)
                    throw new BusinessException($"Object with id = {userId} not found", AppErrorCode.OBJECT_NOT_FOUND);

                var hasPer = config.ConfigProcessDataPers.Where(x => x.UserGroupId == user.UserGroupId).Any();
                if (!user.UserGroup.IsAdmin && !hasPer)
                    throw new BusinessException($"Invalid Permission on this feature!", AppErrorCode.EXECUTE_SP_INVALID_PERMISSION);
            }
            var spParams = await _configProcessDataSPParamRepository.Query(x => x.ConfigProcessDataId == config.Id).ToListAsync();
            var dtoInputParams = dtos.Select(x => x.ParamName).ToList();
            var configParams = spParams.Select(x => x.ParamName).ToList();
            var missingParams = configParams.Except(dtoInputParams).ToArray();
            if (missingParams.Any())
                throw new BusinessException($"Action \"{config.ActionName}\" missing params {string.Join(", ", missingParams)} ", AppErrorCode.MISSING_SP_PARAMS, missingParams);

            var unSupportParams = dtoInputParams.Except(configParams).ToArray();
            if (unSupportParams.Any())
                throw new BusinessException($"Action \"{config.ActionName}\" unsupport params {string.Join(", ", unSupportParams)} ", AppErrorCode.MISSING_SP_PARAMS, unSupportParams);

            var dymcParams = new DynamicParameters();
            var errors = new List<string>();
            spParams.ForEach(dParam =>
            {
                string strParamValue = dtos.FirstOrDefault(x => x.ParamName == dParam.ParamName)?.DataValue?.ToString();
                if (dParam.IsRequired && strParamValue.IsNullOrWhiteSpace())
                {
                    errors.Add($"Tham số \"{dParam.ParamName}\" không được để trống!");
                }
                else if (strParamValue.IsNullOrWhiteSpace())
                {
                    return;
                }
                switch (dParam.DataType)
                {
                    case "Boolean":
                        dymcParams.Add(dParam.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
                        break;
                    case "Interger":
                        dymcParams.Add(dParam.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Float":
                        dymcParams.Add(dParam.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Double);
                        break;
                    case "Decimal":
                        dymcParams.Add(dParam.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Decimal);
                        break;
                    case "UUID":
                        dymcParams.Add(dParam.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                        break;
                    case "Time":
                    case "Date":
                    case "DateTime":
                        Regex validateDateRegex = new Regex(RegexConstants.ISO8061Date);
                        if (strParamValue == null)
                            dymcParams.Add(dParam.ParamName, null, DbType.DateTime2);
                        else if (validateDateRegex.IsMatch(strParamValue))
                            dymcParams.Add(dParam.ParamName, strParamValue == null ? null : strParamValue.FromIso8601String(), DbType.DateTime2);
                        else
                            dymcParams.Add(dParam.ParamName, strParamValue == null ? null : DateTime.ParseExact(strParamValue, CommonConstants.DefaultDateTimeFormat, CultureInfo.CurrentCulture), DbType.DateTime2);
                        break;
                    default:
                        dymcParams.Add(dParam.ParamName, strParamValue, DbType.String);
                        break;
                }
            });
            if (errors.Any())
                throw new BusinessException(string.Join(Environment.NewLine, errors.ToArray()), AppErrorCode.SP_PARAMS_IS_EMPTY);

            var history = new ExecuteSPHistory()
            {
                ConfigProcessDataId = config.Id,
                StoredProcedureName = config.StoredProcedureName,
                ExecuteParams = dtos.Select(x => new { x.ParamName, Value = x.DataValue?.ToString() }).ToJsonString(),
            };
            var isSucess = false;
            var stopwatch = new Stopwatch();
            try
            {
                var connectionString = new StringBuilder(SqlConntionParamKey.ConnectionStringFormat);
                connectionString.Replace(SqlConntionParamKey.ServerName, string.Format("{0},{1}", sqlConfig.IPAddress, sqlConfig.Port));
                connectionString.Replace(SqlConntionParamKey.DatabaseName, sqlConfig.DatabaseName);
                connectionString.Replace(SqlConntionParamKey.SqlUser, sqlConfig.Username);
                connectionString.Replace(SqlConntionParamKey.SqlPassword, sqlConfig.Password);

                stopwatch.Start();
                using (var connection = new SqlConnection(connectionString.ToString()))
                {
                    await connection.ExecuteAsync(config.StoredProcedureName, dymcParams, commandTimeout: 99999, commandType: CommandType.StoredProcedure);
                    isSucess = true;
                }
                history.IsSuccess = isSucess;
            }
            catch (Exception ex)
            {
                isSucess = false;
                history.IsSuccess = isSucess;
                history.ErrorMsg = ex.Message.IsNullOrWhiteSpace() ? "Lỗi cú pháp không xác định. Vui lòng kiểm tra lại Stored Procedure!" : ex.Message;
            }
            finally
            {
                stopwatch.Stop();
                history.ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;
                await _executeSPHistoryRepository.InsertAsync(history);
                await _coreUnitOfWork.CompleteAsync();
            }
            return new SPParamExecuteResDto()
            {
                IsSucess = isSucess,
                ElapsedMilliseconds = history.ElapsedMilliseconds,
                ErrorMsg = history.ErrorMsg
            };
        }

        public async Task<ProcessActionResultDto[]> GetListActionAsync()
        {
            var userId = _currentSession.UserId;
            if (userId == null || (userId.HasValue && userId.Value == Guid.Empty))
                throw new AuthenticationException("User not login to system");

            var user = await _appUserRepository.Query(x => x.Id == userId).Include(x => x.UserGroup).FirstOrDefaultAsync();
            if (user == null)
                throw new BusinessException($"Object with id = {userId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var allPers = new List<ProcessActionResultDto>();
            if (user.UserGroup.IsAdmin)
            {
                allPers = await _configProcessDataRepository.Query()
                                                            .Select(x => new ProcessActionResultDto
                                                            {
                                                                Id = x.Id,
                                                                ActionName = x.ActionName,
                                                                ButtonName = x.ButtonName,
                                                            }).ToListAsync();
            }
            else
            {
                var perOfUseGroupQuery = _configProcessDataPerRepository.Query(x => x.UserGroupId == user.UserGroupId)
                                                                        .Select(x => new ProcessActionResultDto
                                                                        {
                                                                            Id = x.ConfigProcessData.Id,
                                                                            ActionName = x.ConfigProcessData.ActionName,
                                                                            ButtonName = x.ConfigProcessData.ButtonName,
                                                                        });
                var perOfAllGroupQuery = _configProcessDataRepository.Query(x => x.ConfigProcessDataPers.Count() == 0)
                                                                     .Select(x => new ProcessActionResultDto
                                                                     {
                                                                         Id = x.Id,
                                                                         ActionName = x.ActionName,
                                                                         ButtonName = x.ButtonName,
                                                                     });
                allPers = await perOfUseGroupQuery.Union(perOfAllGroupQuery).ToListAsync();
            }
            return allPers.OrderBy(x => x.ButtonName).ToArray();
        }

        public async Task<IPagedResult<ExecuteSPHistoryDto>> GetHistoryAsync(PagingDto pagingDto, ExecuteSPHistoryFilterDto filterDto)
        {
            var historyQuery = _executeSPHistoryRepository.Query(x => x.ConfigProcessDataId == filterDto.ConfigProcessDataId);
            var appUserQuery = _shortAppUserRepository.Query();

            if (!filterDto.SearchKey.IsNullOrEmpty())
            {
                historyQuery = historyQuery.SearchByFields(filterDto.SearchKey, x => x.ErrorMsg);
                appUserQuery = appUserQuery.SearchByFields(filterDto.SearchKey, x => x.Username, x => x.FullName);
            }
            var resultQuery = from h in historyQuery
                              join us in appUserQuery on h.CreatedBy equals us.Id
                              orderby h.CreatedAt descending
                              select new ExecuteSPHistoryDto()
                              {
                                  Id = h.Id,
                                  IsSuccess = h.IsSuccess,
                                  ErrorMsg = h.ErrorMsg,
                                  ExecutedAt = h.CreatedAt.ToSecondsTimestamp(),
                                  CreatedByUser = new Dtos.Account.AppUserDto()
                                  {
                                      Id = us.Id,
                                      Username = us.Username,
                                      FullName = us.FullName,
                                  }
                              };

            var totalRows = await resultQuery.CountAsync();
            var results = await resultQuery.PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                           .ToListAsync();

            var pageRes = new PagedResult<ExecuteSPHistoryDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = totalRows,
                Items = results.ToArray(),
                TotalPages = (int)Math.Ceiling(totalRows / (double)pagingDto.PageSize)
            };
            return pageRes;
        }
    }
}
