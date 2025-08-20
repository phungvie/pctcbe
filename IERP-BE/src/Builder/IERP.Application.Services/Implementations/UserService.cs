using AutoMapper;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Security;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Services.Implementations.Internal;

namespace IERP.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly INotificationService _notificationService;

        private readonly ITokenManager _tokenManager;

        private readonly IMapper _mapper;

        private readonly ILogger<UserService> _logger;

        private IRepository<AppUser> _userRepository => _authenUnitOfWork.GetRepository<AppUser>();

        private IRepository<ShoppingCentre> _shoppingCentreRepository => _coreUnitOfWork.GetRepository<ShoppingCentre>();

        private IRepository<UserDataPermission> _permissionsRepository => _coreUnitOfWork.GetRepository<UserDataPermission>();

        private readonly IUserGroupService _userGroupService;

        private static readonly IdentityOptions _identityOptions = SingletonDependency<IOptions<IdentityOptions>>.Instance.Value;

        public UserService(
            IUnitOfWork<AuthDbContext> authenUnitOfWork,
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IUserGroupService userGroupService,
            INotificationService notificationService,
            ITokenManager tokenManager,
            IMapper mapper,
            ILogger<UserService> logger)
        {
            _authenUnitOfWork = authenUnitOfWork;
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _userGroupService = userGroupService;
            _notificationService = notificationService;
            _tokenManager = tokenManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<bool> CreateAsync(UserCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            Regex validateDateRegex = new Regex(RegexConstants.ValidatePassword);
            if (!validateDateRegex.IsMatch(dto.Password))
                throw new BusinessException("Password must be at least 10 characters containing at least one lowercase letter, one uppercase letter, one number and one special character.", AppErrorCode.INVALID_PASSWORD_FORMAT);

            validateDateRegex = new Regex(RegexConstants.ValidateCharacterPassword);
            if (!validateDateRegex.IsMatch(dto.Password) || dto.Password.ToLower().Contains(dto.Username.ToLower()))
                throw new BusinessException("Password must not contain company name \"ierp\" and username.", AppErrorCode.INVALID_PASSWORD_CHARACTER_FORMAT);

            if (!dto.Password.Equals(dto.ConfirmPassword))
                throw new BusinessException("The password and confirmation password do not match.", AppErrorCode.CONFIRM_PASSWORD_NOT_MATCH);

            if (_userRepository.Count(o => o.Username == dto.Username) > 0)
                throw new BusinessException("Username already exists.", AppErrorCode.USERNAME_ALREADY_EXISTS);

            var user = _mapper.Map<AppUser>(dto);
            var salt = Crypto.GetSecureSalt();
            user.Password = Crypto.EncryptPassword(dto.Password, salt);
            user.PasswordSalt = Convert.ToBase64String(salt);
            user.Id = Guid.NewGuid();
            user.HasRequireChangePassword = true;
            user.RequireChangePasswordDate = DateTime.Now;
            await _userRepository.InsertAsync(user);
            _logger.LogInformation("End: CreateAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<IPagedResult<UserResultDto>> FilterAsync(PagingDto paging, UserFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _userRepository.Query(o => (filterDto.Status.IsNullOrWhiteSpace() || o.Status == filterDto.Status)
                                            && (filterDto.UserGroupId == null || o.UserGroupId == filterDto.UserGroupId)
                                        )
                                       .SearchByFields(filterDto.SearchKey, o => o.DepartmentName, o => o.Email, o => o.Username)
                                       .OrderByDescending(o => o.CreatedAt);

            var total = await query.CountAsync();
            var users = await query.Include(o => o.UserGroup).AsNoTracking().PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<UserResultDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<UserResultDto[]>(users),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<UserDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var user = await _userRepository.Query(o => o.Id == id).Include(o => o.UserGroup).FirstOrDefaultAsync();
            if (user == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<UserDto>(user);
        }

        public async Task<LoginResult> LoginAsync(LoginRequestDto dto)
        {
            _logger.LogInformation("Begin: LoginAsync");
            var userToVerify = await _userRepository.GetFirstOrDefaultAsync(user => user.Username == dto.Username);
            if (userToVerify == null)
            {
                return new LoginResult(LoginResultType.InvalidUserNameOrPassword);
            }
            string warningCode = string.Empty;
            if (!userToVerify.Password.Equals(Crypto.EncryptPassword(dto.Password, Convert.FromBase64String(userToVerify.PasswordSalt)), StringComparison.OrdinalIgnoreCase))
            {
                userToVerify.AccessFailedCount += 1;
                if (userToVerify.AccessFailedCount > _identityOptions.MaxFailedAccessAttempts)
                {
                    userToVerify.Status = UserStatus.InActive.ToString();
                    await _userRepository.UpdateAsync(userToVerify);
                    await _authenUnitOfWork.CompleteAsync();
                    _logger.LogInformation("End: ChangeActivityUser");
                    return new LoginResult(LoginResultType.UserIsLockedForIncorrectPassword);
                }
                await _userRepository.UpdateAsync(userToVerify);
                await _authenUnitOfWork.CompleteAsync();
                return new LoginResult(LoginResultType.InvalidUserNameOrPassword);
            }
            if (userToVerify.AccessFailedCount > _identityOptions.MaxFailedAccessAttempts)
            {
                return new LoginResult(LoginResultType.UserIsLockedForIncorrectPassword);
            }
            if (userToVerify.HasRequireChangePassword == true && (DateTime.Now.Date - userToVerify.RequireChangePasswordDate?.Date)?.Days > _identityOptions.MaxExpiredDays)
            {
                //_logger.LogInformation("Begin: ChangeActivityUser");
                //userToVerify.Status = UserStatus.InActive.ToString();
                //await _userRepository.UpdateAsync(userToVerify);
                //await _authenUnitOfWork.CompleteAsync();
                //_logger.LogInformation("End: ChangeActivityUser");
                warningCode = LoginResultType.UserIsLockedByPasswordExpired.ToString();
            }
            if (userToVerify.Status == UserStatus.InActive.ToString())
            {
                return new LoginResult(LoginResultType.UserInActive);
            }
            userToVerify.AccessFailedCount = 0;
            await _userRepository.UpdateAsync(userToVerify);
            await _authenUnitOfWork.CompleteAsync();

            var token = await Task.Run(() => _tokenService.GenerateTokensAsync(userToVerify.Id));

            _logger.LogInformation("End: LoginAsync");
            return new LoginResult(new JwtTokenResultDto()
            {
                UserId = userToVerify.Id,
                UserName = userToVerify.Username,
                FullName = userToVerify.FullName,
                HasRequireChangePassword = userToVerify.HasRequireChangePassword,
                WarningCode = warningCode,
                AccessToken = token.Item1,
                RefreshToken = token.Item2,
            });
        }

        public async Task<PasswordResultDto> ResetPasswordAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ResetPasswordAsync");
            var user = await _userRepository.FindByIdAsync(dto.Id);
            if (user == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var password = Crypto.GeneratePassword();
            var salt = Crypto.GetSecureSalt();
            var passwordHash = Crypto.EncryptPassword(password, salt);

            user.Password = passwordHash;
            user.PasswordSalt = Convert.ToBase64String(salt);
            user.HasRequireChangePassword = true;
            user.RequireChangePasswordDate = DateTime.Now;
            user.AccessFailedCount = 0;
            await _userRepository.UpdateAsync(user);
            await _authenUnitOfWork.CompleteAsync();

            _logger.LogInformation("End: ResetPasswordAsync");
            return new PasswordResultDto()
            {
                Id = dto.Id,
                Password = password
            };
        }

        public async Task<bool> UpdateAsync(UserUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var user = await _userRepository.FindByIdAsync(dto.Id);
            if (user == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            user = _mapper.Map(dto, user);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("End: UpdateAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(AccountUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var user = await _userRepository.FindByIdAsync(_currentSession.UserId);
            if (user == null)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            user = _mapper.Map(dto, user);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("End: UpdateAsync");
            return (await _authenUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ChangeActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var user = await _userRepository.FindByIdAsync(dto.Id);
            if (user == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            user.Status = user.Status == UserStatus.Active.ToString() ? UserStatus.InActive.ToString() : UserStatus.Active.ToString();
            await _userRepository.UpdateAsync(user);
            var iSuccess = (await _authenUnitOfWork.CompleteAsync()) > 0;
            if (user.Status == UserStatus.InActive.ToString())
            {
                BackgroundJob.Enqueue(() => _notificationService.PushDisableUserNotificationHubAsync(user.Id));
            }
            _logger.LogInformation("End: UpdateAsync");
            return iSuccess;
        }

        public async Task<bool> LogoutAsync()
        {
            try
            {
                await _tokenManager.DeactivateAsync();
            }
            catch (Exception e)
            {
                _logger.LogInformation($"LogoutAsync: Deactivate Token Failed {e.Message}");
            }
            return true;
        }

        public async Task<AccountInfoDto> InfoAsync()
        {
            _logger.LogInformation("Begin: InfoAsync");
            var user = await _userRepository.FindByIdAsync(_currentSession.UserId);
            if (user == null)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var permissions = await _userGroupService.GetFeatureById(user.UserGroupId);
            var userResult = _mapper.Map<AccountInfoDto>(user);
            userResult.Permissions = permissions;

            _logger.LogInformation("End: InfoAsync");
            return userResult;
        }

        public async Task<bool> ChangePasswordAsync(UserUpdatePassword dto)
        {
            var user = await _userRepository.FindByIdAsync(_currentSession.UserId);
            if (user == null)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (!user.Password.Equals(Crypto.EncryptPassword(dto.OldPassword, Convert.FromBase64String(user.PasswordSalt)), StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Old password is incorrect!", AppErrorCode.WRONG_OLD_PASSWORD);

            if (user.Password.Equals(dto.OldPassword))
                throw new BusinessException("The new password cannot be the same as the old password!", AppErrorCode.WRONG_SAME_OLD_PASSWORD);

            Regex validateDateRegex = new Regex(RegexConstants.ValidatePassword);
            if (!validateDateRegex.IsMatch(dto.Password))
                throw new BusinessException("Password must be at least 10 characters containing at least one lowercase letter, one uppercase letter, one number and one special character.", AppErrorCode.INVALID_PASSWORD_FORMAT);

            validateDateRegex = new Regex(RegexConstants.ValidateCharacterPassword);
            if (!validateDateRegex.IsMatch(dto.Password) || dto.Password.ToLower().Contains(user.Username.ToLower()))
                throw new BusinessException("Password must not contain company name \"ierp\" and username.", AppErrorCode.INVALID_PASSWORD_CHARACTER_FORMAT);

            user = _mapper.Map(dto, user);
            var salt = Crypto.GetSecureSalt();
            user.Password = Crypto.EncryptPassword(dto.Password, salt);
            user.PasswordSalt = Convert.ToBase64String(salt);
            user.HasRequireChangePassword = false;
            user.RequireChangePasswordDate = DateTime.Now;
            user.AccessFailedCount = 0;
            await _userRepository.UpdateAsync(user);
            bool isSucesss = (await _authenUnitOfWork.CompleteAsync()) > 0;
            _logger.LogInformation("End: ChangePasswordAsync");
            BackgroundJob.Enqueue(() => _notificationService.PushPasswordChangeNotificationHubAsync(user.Id));
            try
            {
                await _tokenManager.DeactivateAsync();
            }
            catch (Exception e)
            {
                _logger.LogInformation($"ChangePasswordAsync: Deactivate Token Failed {e.Message}");
            }
            return isSucesss;
        }

        public async Task<UserDataPermissionResultDto> GetUserDataPermissionAsync(Guid userId)
        {
            var permissions = await _permissionsRepository.Query(x => x.UserId == userId).ToListAsync();
            var shoppingCentres = await _shoppingCentreRepository.Query().ToListAsync();
            var userPermissions = new List<UserDataPermissionDto>();
            shoppingCentres.ForEach(shop =>
            {
                userPermissions.Add(new UserDataPermissionDto()
                {
                    ShoppingCentre = _mapper.Map<ShoppingCentreShortDto>(shop),
                    IsSelected = permissions.Any(x => x.ShoppingCentreId == shop.Id)
                });
            });
            return new UserDataPermissionResultDto()
            {
                UserId = userId,
                Permissions = userPermissions
            };
        }

        public async Task<bool> UpdateUserDataPermissionAsync(UserDataPermissionResultDto dto)
        {
            var seletedList = dto.Permissions.Where(x => x.IsSelected).Select(x => new UserDataPermission
            {
                UserId = dto.UserId,
                ShoppingCentreId = x.ShoppingCentre.Id
            }).ToList();
            var isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _permissionsRepository.Query(x => x.UserId == dto.UserId).ExecuteDeleteAsync();
                    await _permissionsRepository.BulkInsertAsync(seletedList);
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        public UserCheckActiveResDto CheckUserActive()
        {
            var user = _userRepository.Query(x => x.Id == _currentSession.UserId).FirstOrDefault();
            if (user == null)
                throw new BusinessException("Object not found", AppErrorCode.OBJECT_NOT_FOUND);

            return new UserCheckActiveResDto()
            {
                IsActive = user.Status == UserStatus.Active.ToString(),
                HasRequireChangePassword = user.HasRequireChangePassword,
                RequireChangePasswordDate = user.RequireChangePasswordDate,
            };
        }

        public async Task<IPagedResult<UserShortDto>> FilterWithoutPermissionAsync(PagingDto paging, FilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterWithoutPermissionAsync");
            var query = _userRepository.Query();
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, o => o.FullName);

            var total = await query.CountAsync();
            var users = await query.AsNoTracking()
                                   .OrderBy(o => o.FullName)
                                   .PageBy(paging.PageNumber * paging.PageSize, paging.PageSize)
                                   .ToArrayAsync();

            var result = new PagedResult<UserShortDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<UserShortDto[]>(users),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };
            _logger.LogInformation("End: FilterWithoutPermissionAsync");
            return result;


        }
    }
}
