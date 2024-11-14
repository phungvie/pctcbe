using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Application.Services.Hubs;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Identity.Entities.Identity;
using CoreIndentity = IERP.Core.Entities.Identity;

namespace IERP.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<AuthDbContext> _appAuthenUnitOfWork;

        private readonly IMapper _mapper;

        private readonly IApiSession _currentUser;

        private readonly ILogger<NotificationService> _logger;

        private readonly IConnectionManager _connectionManager;

        private IRepository<Notification> _notificationRepository => _coreUnitOfWork.GetRepository<Notification>();

        private IRepository<AppUser> _userRepository => _appAuthenUnitOfWork.GetRepository<AppUser>();

        private IRepository<UserGroup> _userGroupRepository => _appAuthenUnitOfWork.GetRepository<UserGroup>();

        private IRepository<UserGroupFeature> _featureRepository => _appAuthenUnitOfWork.GetRepository<UserGroupFeature>();

        private IRepository<CoreIndentity.UserDataPermission> _userDataPermissionRepository => _coreUnitOfWork.GetRepository<CoreIndentity.UserDataPermission>();

        private readonly IHubContext<NotificationHub, INotificationHub> _templateNotificationHub;

        public NotificationService(
            IMapper mapper,
            IApiSession currentUser,
            IConnectionManager connectionManager,
            ILogger<NotificationService> logger,
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IUnitOfWork<AuthDbContext> appAuthenUnitOfWork,
            IHubContext<NotificationHub, INotificationHub> templateNotificationHub)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _appAuthenUnitOfWork = appAuthenUnitOfWork;
            _connectionManager = connectionManager;
            _currentUser = currentUser;
            _mapper = mapper;
            _logger = logger;
            _templateNotificationHub = templateNotificationHub;
        }

        public async Task<IPagedResult<NotificationDto>> FilterAsync(PagingDto paging, NotificationFilterDto filterDto)
        {
            _logger.LogInformation("Begin: NotificationService - FilterAsync");
            var query = _notificationRepository.Query(x => (filterDto.IsRead == null || x.IsRead == filterDto.IsRead)
                                                    && x.SendToUser == filterDto.UserId)
                                               .OrderByDescending(x => x.CreatedAt);
            var total = await query.CountAsync();
            var notifications = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var unreadCount = await _notificationRepository.Query(x => x.SendToUser == filterDto.UserId && x.IsRead == false).CountAsync();
            var result = new PagedResult<NotificationDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<NotificationDto[]>(notifications),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize),
                ExtraData = new
                {
                    UnreadCount = unreadCount
                }
            };
            _logger.LogInformation("End: NotificationService - FilterAsync");
            return result;
        }

        public async Task<bool> MakeAsReadAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: NotificationService - UpdateAsync");
            var notification = await _notificationRepository.Query(x => x.SendToUser == _currentUser.UserId && x.Id == dto.Id).FirstOrDefaultAsync();
            if (notification == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            notification.IsRead = true;
            await _notificationRepository.UpdateAsync(notification);
            _logger.LogInformation("End: NotificationService - UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task PushTemplateNotificationAsync(NotificationCreateDto dto)
        {
            _logger.LogInformation("Begin: NotificationService - PushTemplateNotificationAsync");
            var notifies = new List<Notification>();
            var features = await _featureRepository.Query(x => x.Feature.Name == dto.ModuleName)
                                                   .Include(x => x.Feature)
                                                   .Where(x => (x.ApprovePermission == ApprovePermission.Allowed.ToString()
                                                            || x.OtherPermission == OtherPermission.Allowed.ToString()))
                                                   .ToListAsync();

            var userGroupIds = features.Select(x => x.UserGroupId).Distinct().ToList();
            var adminGroupIds = await _userGroupRepository.Query(x => x.IsAdmin == true).Select(x => x.Id).ToListAsync();
            var allUserGroupIds = userGroupIds.Union(adminGroupIds).ToArray();

            List<Guid> userIds = new List<Guid>();

            if(dto.ShoppingCenterId != null && dto.ShoppingCenterId != Guid.Empty)
            {
                var userGroupHasPerIds = await _featureRepository.Query(x => allUserGroupIds.Contains(x.UserGroupId) && x.Feature.Name == dto.ModuleName)
                                                                 .Where(x => x.ViewPermission == ViewPermission.Company.ToString() || x.UserGroup.IsAdmin == true)
                                                                 .Select(x => x.UserGroupId)
                                                                 .ToListAsync();

                var hasAllPerUserIds = await _userRepository.Query(x => userGroupHasPerIds.Contains(x.UserGroupId))
                                                            .Select(x => x.Id)
                                                            .ToListAsync();

                var userHasPers = await _userRepository.Query(x => allUserGroupIds.Contains(x.UserGroupId))
                                                       .Select(x => x.Id)
                                                       .ToListAsync();
                var userHasDataPers = await _userDataPermissionRepository.Query(x => userHasPers.Contains(x.UserId) && x.ShoppingCentreId == dto.ShoppingCenterId)
                                                                         .Select(x => x.UserId)
                                                                         .ToListAsync();

                userIds = hasAllPerUserIds.Concat(userHasDataPers)
                                          .ToList();
            }
            else
            {
                userIds = await _userRepository.Query(x => allUserGroupIds.Contains(x.UserGroupId))
                                               .Select(x => x.Id)
                                               .ToListAsync();
            }

            if (dto.CreatedBy.HasValue && !userIds.Contains(dto.CreatedBy.Value))
                userIds.Add(dto.CreatedBy.Value);

            var dateNow = DateTime.Now;
            userIds.Distinct().All(userId =>
            {
                notifies.Add(new Notification()
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = dateNow,
                    ModuleName = dto.ModuleName,
                    Message = dto.Message,
                    RefId = dto.RefId,
                    RefNo = dto.RefNo,
                    RefType = dto.RefType,
                    SendToUser = userId,
                    RefSearchKey = dto.RefSearchKey,
                    RefDate = dto.RefDate,
                    RefStatus = dto.RefStatus,
                    IsRead = false
                });
                return true;
            });
            await _notificationRepository.BulkInsertAsync(notifies);

            var connections = _connectionManager.GetUserConnections(userIds);
            if (connections != null && connections.Count > 0)
            {
                foreach (var userConnections in connections)
                {
                    var notificationToUser = notifies.FirstOrDefault(x => x.SendToUser == userConnections.Key);
                    foreach (var connectionId in userConnections.Value)
                    {
                        await _templateNotificationHub.Clients.Client(connectionId).SendMessage(_mapper.Map<NotificationDto>(notificationToUser));
                    }
                }
            }
            _logger.LogInformation("End: NotificationService - PushTemplateNotificationAsync");
        }

        public async Task PushDisableUserNotificationHubAsync(Guid userId)
        {
            var connections = _connectionManager.GetUserConnections(userId);
            if (connections != null && connections.Count > 0)
            {
                foreach (var connectionId in connections)
                {
                    await _templateNotificationHub.Clients.Client(connectionId).SendDisableUser();
                }
            }
        }

        public async Task PushPasswordChangeNotificationHubAsync(Guid userId)
        {
            var connections = _connectionManager.GetUserConnections(userId);
            if (connections != null && connections.Count > 0)
            {
                foreach (var connectionId in connections)
                {
                    await _templateNotificationHub.Clients.Client(connectionId).SendDisabledToken();
                }
            }
        }

        public async Task<bool> MakeAsReadAllAsync()
        {
            var dateNow = DateTime.UtcNow;
            _notificationRepository.Query(x => x.SendToUser == _currentUser.UserId)
                                   .ExecuteUpdate(p => p.SetProperty(x => x.IsRead, x => true)
                                                        .SetProperty(x => x.ModifiedAt, x => dateNow));
            return true;
        }

        public async Task PushTemplateNotificationAsync(FootfallNotificationCreateDto dto)
        {
            _logger.LogInformation("Begin: NotificationService - PushTemplateNotificationAsync");
            var notifies = new List<Notification>();

            // Get all user has notify roles
            var features = await _featureRepository.Query(x => x.Feature.Name == dto.ModuleName)
                                                   .Include(x => x.Feature)
                                                   .Where(x => (x.ApprovePermission == ApprovePermission.Allowed.ToString()
                                                            || x.OtherPermission == OtherPermission.Allowed.ToString()))
                                                   .ToListAsync();

            var userGroupIds = features.Select(x => x.UserGroupId).Distinct().ToList();
            var adminGroupIds = await _userGroupRepository.Query(x => x.IsAdmin == true).Select(x => x.Id).ToListAsync();

            var allUserGroupIds = userGroupIds.Union(adminGroupIds).ToArray();

            var userGroupHasPerIds = await _featureRepository.Query(x => allUserGroupIds.Contains(x.UserGroupId) && x.Feature.Name == dto.ModuleName)
                                                             .Where(x => x.ViewPermission == ViewPermission.Company.ToString() || x.UserGroup.IsAdmin == true)
                                                             .Select(x => x.UserGroupId)
                                                             .ToListAsync();

            var hasAllPerUserIds = await _userRepository.Query(x => userGroupHasPerIds.Contains(x.UserGroupId))
                                                        .Select(x => x.Id)
                                                        .ToListAsync();

            var userHasPers = await _userRepository.Query(x => allUserGroupIds.Contains(x.UserGroupId)).Select(x => x.Id).ToListAsync();
            var userHasDataPers = await _userDataPermissionRepository.Query(x => userHasPers.Contains(x.UserId) && x.ShoppingCentreId == dto.ShoppingCentreId)
                                                                     .Select(x => x.UserId)
                                                                     .ToListAsync();

            var userIds = hasAllPerUserIds.Concat(userHasDataPers).ToList();
            if (dto.CreatedBy.HasValue && !userIds.Contains(dto.CreatedBy.Value))
                userIds.Add(dto.CreatedBy.Value);

            var dateNow = DateTime.Now;
            userIds.Distinct().All(userId =>
            {
                notifies.Add(new Notification()
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = dateNow,
                    ModuleName = dto.ModuleName,
                    Message = dto.Message,
                    RefId = dto.RefId,
                    RefNo = dto.RefNo,
                    RefType = dto.RefType,
                    SendToUser = userId,
                    RefSearchKey = dto.RefSearchKey,
                    RefDate = dto.RefDate,
                    RefStatus = dto.RefStatus,
                    IsRead = false
                });
                return true;
            });
            await _notificationRepository.BulkInsertAsync(notifies);

            var connections = _connectionManager.GetUserConnections(userIds);
            if (connections != null && connections.Count > 0)
            {
                foreach (var userConnections in connections)
                {
                    var notificationToUser = notifies.FirstOrDefault(x => x.SendToUser == userConnections.Key);
                    foreach (var connectionId in userConnections.Value)
                    {
                        await _templateNotificationHub.Clients.Client(connectionId).SendMessage(_mapper.Map<NotificationDto>(notificationToUser));
                    }
                }
            }
            _logger.LogInformation("End: NotificationService - PushTemplateNotificationAsync");
        }
    }
}
