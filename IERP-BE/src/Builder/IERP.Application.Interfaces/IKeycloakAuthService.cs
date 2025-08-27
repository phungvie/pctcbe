using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IKeycloakAuthService
    {
        Task<KeycloakTokenResponseDto?> GetTokenAsync(string username, string password);

        Task<RefreshTokenDto> RefreshTokenKeyCloakAsync(string refreshToken);

        Task<bool> ChangePasswordKeyCloakAsync(string userId, string userName, string oldPassword, string newPassword);
    }
}
