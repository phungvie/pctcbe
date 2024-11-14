using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Interfaces;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Identity.Entities.Identity;

namespace IERP.Services.Implementations
{
    public class DataPermissionService : IDataPermissionService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<AuthDbContext> _authUnitOfWork;

        private readonly ILogger<DataPermissionService> _logger;

        private readonly INotificationService _notificationService;

        private readonly IApiSession _currentSession;

        private IRepository<AppUser> _userRepository => _authUnitOfWork.GetRepository<AppUser>();

        private IRepository<UserGroupFeature> _userGroupFeatureRepository => _authUnitOfWork.GetRepository<UserGroupFeature>();

        private IRepository<UserDataPermission> _permissionsRepository => _coreUnitOfWork.GetRepository<UserDataPermission>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        public DataPermissionService(
            IMapper mapper,
            IApiSession currentSession,
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IUnitOfWork<AuthDbContext> authUnitOfWork,
            INotificationService notificationService,
            ILogger<DataPermissionService> logger)
        {
            _mapper = mapper;
            _logger = logger;
            _currentSession = currentSession;
            _coreUnitOfWork = coreUnitOfWork;
            _authUnitOfWork = authUnitOfWork;
            _notificationService = notificationService;
        }

        public async Task<IList<Guid>> GetShoppingCentrePermissionAsync(string moduleName)
        {
            var shoppingCentreIds = new List<Guid>();
            var user = await _userRepository.Query(x => x.Id == _currentSession.UserId)
                                            .Include(x => x.UserGroup)
                                            .FirstOrDefaultAsync();
            if (user == null)
                return new List<Guid>();

            var isViewAllCompany = await _userGroupFeatureRepository.Query(x => x.Feature.Name == moduleName
                                                                      && x.ViewPermission == ViewPermission.Company.ToString()
                                                                      && x.UserGroupId == user.UserGroupId).AnyAsync();

            if (user.UserGroup.IsAdmin || isViewAllCompany)
            {
                shoppingCentreIds = await _shoppingCentreRepository.Query().Select(x => x.Id).ToListAsync();
            }
            else
            {
                shoppingCentreIds = await _permissionsRepository.Query(x => x.UserId == _currentSession.UserId)
                                                                .Select(x => x.ShoppingCentreId)
                                                                .ToListAsync();
            }
            return shoppingCentreIds;
        }

        public async Task<IList<Guid>> GetShoppingCentrePermissionByUserAsync(string moduleName, Guid? userId)
        {
            var shoppingCentreIds = new List<Guid>();
            var user = await _userRepository.Query(x => x.Id == userId)
                                            .Include(x => x.UserGroup)
                                            .FirstOrDefaultAsync();
            if (user == null)
                return new List<Guid>();

            var isViewAllCompany = await _userGroupFeatureRepository.Query(x => x.Feature.Name == moduleName
                                                                      && x.ViewPermission == ViewPermission.Company.ToString()
                                                                      && x.UserGroupId == user.UserGroupId).AnyAsync();

            if (user.UserGroup.IsAdmin || isViewAllCompany)
            {
                shoppingCentreIds = await _shoppingCentreRepository.Query().Select(x => x.Id).ToListAsync();
            }
            else
            {
                shoppingCentreIds = await _permissionsRepository.Query(x => x.UserId == userId)
                                                                .Select(x => x.ShoppingCentreId)
                                                                .ToListAsync();
            }
            return shoppingCentreIds;
        }
    }
}
