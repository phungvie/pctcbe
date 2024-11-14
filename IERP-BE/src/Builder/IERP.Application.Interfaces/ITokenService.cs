using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;

namespace IERP.Application.Interfaces
{
    public interface ITokenService
    {
        Task<Tuple<string, string>> GenerateTokensAsync(Guid userId, string? oldTokenInstanceId = null);

        Task<ValidateRefreshTokenResponse> ValidateRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest);
    }
}
