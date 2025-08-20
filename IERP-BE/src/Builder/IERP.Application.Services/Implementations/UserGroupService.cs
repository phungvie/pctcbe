using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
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
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Identity;
using IERP.Identity.Entities.Identity;
using IERP.Services.Helpers;

namespace IERP.Services.Implementations
{
    public class UserGroupService : IUserGroupService
    {
        private readonly IApiSession _apiSession;

        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<UserGroupService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private IRepository<AppUser> _userRepository => _authenUnitOfWork.GetRepository<AppUser>();

        private IRepository<UserGroup> _userGroupRepository => _authenUnitOfWork.GetRepository<UserGroup>();

        private IRepository<Module> _moduleRepository => _authenUnitOfWork.GetRepository<Module>();

        private IRepository<Feature> _featureRepository => _authenUnitOfWork.GetRepository<Feature>();

        private IRepository<UserGroupFeature> _groupFeatureRepository => _authenUnitOfWork.GetRepository<UserGroupFeature>();

        public UserGroupService(
            IUnitOfWork<AuthDbContext> authenUnitOfWork,
            IMenoryCacheManager menoryCacheManager,
            IApiSession apiSession,
            IMapper mapper,
            ILogger<UserGroupService> logger)
        {
            _authenUnitOfWork = authenUnitOfWork;
            _menoryCacheManager = menoryCacheManager;
            _apiSession = apiSession;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<UserGroupResultDto>> FilterAsync(PagingDto pagingDto, FilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _userGroupRepository.Query().SearchByFields(filterDto.SearchKey, o => o.Name);
            var userGroups = await query.PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                        .Select(x => new UserGroupResultDto()
                                        {
                                            Id = x.Id,
                                            Name = x.Name,
                                            Description = x.Description,
                                            CreatedAt = x.CreatedAt.ToSecondsTimestamp(),
                                            IsAdmin = x.IsAdmin,
                                            NumberOfChildren = x.AppUsers.Count()
                                        }).ToArrayAsync();

            var total = await query.CountAsync();
            var result = new PagedResult<UserGroupResultDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = userGroups,
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<UserGroupDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var userGroup = await _userGroupRepository.FindByIdAsync(id);
            var result = _mapper.Map<UserGroupDto>(userGroup);
            result.Modules = await GetFeatureById(id);

            _logger.LogInformation("End: GetAsync");
            return result;
        }

        public async Task<bool> CreateAsync(UserGroupCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var userGroup = _mapper.Map<UserGroup>(dto);
            userGroup.Id = Guid.NewGuid();
            var features = new List<UserGroupFeature>();
            foreach (var module in dto.Modules)
            {
                module.Features?.All(f =>
                {
                    var feature = new UserGroupFeature()
                    {
                        FeatureId = f.Id,
                        UserGroupId = userGroup.Id,
                        ViewPermission = f.ViewPermission?.Value,
                        CreatePermission = f.CreatePermission?.Value,
                        ManagerPermission = f.ManagerPermission?.Value,
                        ApprovePermission = f.ApprovePermission?.Value,
                        OtherPermission = f.OtherPermission?.Value
                    };
                    features.Add(feature);
                    return true;
                });
            }
            var isSuccess = false;
            using (var transaction = _authenUnitOfWork.Context.Database.BeginTransaction())
            {
                await _userGroupRepository.InsertAsync(userGroup);
                await _groupFeatureRepository.BulkInsertAsync(features.ToArray());
                isSuccess = await _authenUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                transaction.Commit();
            }
            if (isSuccess)
                _menoryCacheManager.DeleteCache(MemoryCachingKey.FEATURE_ROLES);

            _logger.LogInformation("End: CreateAsync");
            return isSuccess;
        }

        public async Task<bool> UpdateAsync(UserGroupUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var userGroup = _userGroupRepository.FindById(dto.Id);
            if (userGroup == null)
                throw new BusinessException("Object not found", AppErrorCode.OBJECT_NOT_FOUND);

            userGroup = _mapper.Map(dto, userGroup);
            var features = new List<UserGroupFeature>();
            foreach (var module in dto.Modules)
            {
                module.Features?.All(f =>
                {
                    var feature = new UserGroupFeature()
                    {
                        FeatureId = f.Id,
                        UserGroupId = userGroup.Id,
                        ViewPermission = f.ViewPermission?.Value,
                        CreatePermission = f.CreatePermission?.Value,
                        ManagerPermission = f.ManagerPermission?.Value,
                        ApprovePermission = f.ApprovePermission?.Value,
                        OtherPermission = f.OtherPermission?.Value
                    };
                    features.Add(feature);
                    return true;
                });
            }
            var isSuccess = false;
            using (var transaction = _authenUnitOfWork.Context.Database.BeginTransaction())
            {
                await _userGroupRepository.UpdateAsync(userGroup);
                await _groupFeatureRepository.Query(o => o.UserGroupId == dto.Id).ExecuteDeleteAsync();
                await _groupFeatureRepository.BulkInsertAsync(features.ToArray());
                isSuccess = await _authenUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                transaction.Commit();
            }
            if (isSuccess)
                _menoryCacheManager.DeleteCache(MemoryCachingKey.FEATURE_ROLES);

            _logger.LogInformation("End: UpdateAsync");
            return isSuccess;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var userNumber = await _userRepository.CountAsync(us => us.UserGroupId == dto.Id);
            if (userNumber > 0)
                throw new BusinessException("User group has been used.", AppErrorCode.USERGROUP_HAS_BEEN_USED);

            var userGroup = await _userGroupRepository.FindByIdAsync(dto.Id);
            if (userGroup == null)
                throw new BusinessException("Object not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _userGroupRepository.DeleteAsync(userGroup);
            var isSuccess = await _authenUnitOfWork.CompleteAsync() > 0;
            if (isSuccess)
                _menoryCacheManager.DeleteCache(MemoryCachingKey.FEATURE_ROLES);

            _logger.LogInformation("End: DeleteAsync");
            return isSuccess;
        }

        public async Task<IEnumerable<ModuleDto>> GetFeatureById(Guid id)
        {
            _logger.LogInformation("Begin: GetFeatureById");
            var userGroup = await _userGroupRepository.FindByIdAsync(id);
            var groupFeatureQuery = _groupFeatureRepository.Query(x => x.UserGroupId == id)
                                                           .Include(x => x.UserGroup);

            var featureQuery = _featureRepository.Query().GroupJoin(
                            groupFeatureQuery,
                            f => f.Id,
                            gf => gf.FeatureId,
                            (x, y) => new { Feature = x, GroupFeatures = y })
                        .SelectMany(
                            x => x.GroupFeatures.DefaultIfEmpty(),
                            (x, y) => new
                            {
                                Feature = x.Feature,
                                GroupFeature = new
                                {
                                    y.UserGroupId,
                                    y.FeatureId,
                                    userGroup.IsAdmin,
                                    ViewPermission = userGroup.IsAdmin ? ViewPermission.Company.ToString() : y.ViewPermission,
                                    CreatePermission = userGroup.IsAdmin ? CreatePermission.Allowed.ToString() : y.CreatePermission,
                                    ManagerPermission = userGroup.IsAdmin ? ManagerPermission.Allowed.ToString() : y.ManagerPermission,
                                    ApprovePermission = userGroup.IsAdmin ? ApprovePermission.Allowed.ToString() : y.ApprovePermission,
                                    OtherPermission = userGroup.IsAdmin ? OtherPermission.Allowed.ToString() : y.OtherPermission
                                }
                            });

            var results = _moduleRepository.Query().GroupJoin(featureQuery, m => m.Id, f => f.Feature.ModuleId, (m, f) =>
                new ModuleDto
                {
                    Id = m.Id,
                    Description = m.Description,
                    Name = m.Name,
                    SortOrder = m.SortOrder,
                    Features = f.Select(o => new FeatureDto()
                    {
                        Id = o.Feature.Id,
                        Name = o.Feature.Name,
                        Description = o.Feature.Description,
                        SortOrder = o.Feature.SortOrder,
                        IsAdmin = o.GroupFeature.IsAdmin,
                        ViewPermission = o.GroupFeature.ViewPermission.ToDictionaryItemDto<ViewPermission>(),
                        CreatePermission = o.GroupFeature.CreatePermission.ToDictionaryItemDto<CreatePermission>(),
                        ManagerPermission = o.GroupFeature.ManagerPermission.ToDictionaryItemDto<ManagerPermission>(),
                        ApprovePermission = o.GroupFeature.ApprovePermission.ToDictionaryItemDto<ApprovePermission>(),
                        OtherPermission = o.GroupFeature.OtherPermission.ToDictionaryItemDto<OtherPermission>()
                    }).OrderBy(x => x.SortOrder)
                }
            ).OrderBy(x => x.SortOrder);

            _logger.LogInformation("End: GetFeatureById");
            return results.ToArray();
        }
    }
}
