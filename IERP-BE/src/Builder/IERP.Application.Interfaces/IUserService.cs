using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IUserService
    {
        Task<LoginResult> LoginAsync(LoginRequestDto dto);

        Task<UserDto> GetAsync(Guid id);

        Task<bool> LogoutAsync();

        Task<AccountInfoDto> InfoAsync();

        Task<PasswordResultDto> ResetPasswordAsync(EntityDto dto);

        Task<IPagedResult<UserResultDto>> FilterAsync(PagingDto pagingDto, UserFilterDto userFilterDto);

        Task<bool> CreateAsync(UserCreateDto dto);

        Task<bool> UpdateAsync(UserUpdateDto dto);

        Task<bool> ChangeActivityAsync(EntityDto dto);

        Task<bool> ChangePasswordAsync(UserUpdatePassword dto);

        Task<UserDataPermissionResultDto> GetUserDataPermissionAsync(Guid userId);

        Task<bool> UpdateUserDataPermissionAsync(UserDataPermissionResultDto dto);

        Task<bool> UpdateAsync(AccountUpdateDto dto);

        UserCheckActiveResDto CheckUserActive();

        Task<IPagedResult<UserShortDto>> FilterWithoutPermissionAsync(PagingDto pagingDto, FilterDto filterDto);
    }
}
