using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Security;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Identity;
using IERP.Core.Entities.Main;
using IERP.Identity.Entities.Identity;
using IERP.Services.Helpers;

namespace IERP.Services.Implementations
{
    public class JwtTokenService : ITokenService
    {
        private readonly IApiSession _currentUser;

        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;

        private readonly ILogger<JwtTokenService> _logger;

        private readonly ITokenManager _tokenManager;

        private IRepository<AppUser> _userRepository => _authenUnitOfWork.GetRepository<AppUser>();

        private IRepository<UserRefreshToken> _refreshTokenRepository => _authenUnitOfWork.GetRepository<UserRefreshToken>();

        public JwtTokenService(
            IUnitOfWork<AuthDbContext> authenUnitOfWork,
            IApiSession currentUser,
            ILogger<JwtTokenService> logger,
            ITokenManager tokenManager)
        {
            _authenUnitOfWork = authenUnitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _tokenManager = tokenManager;
        }

        public async Task<Tuple<string, string>> GenerateTokensAsync(Guid userId, string? oldTokenInstanceId = null)
        {
            _logger.LogInformation("Begin: GenerateTokensAsync");
            var (tokenInstanceId, accessToken) = await TokenHelper.GenerateAccessToken(userId);
            var refreshToken = await TokenHelper.GenerateRefreshToken();
            var userRecord = await _userRepository.Query(e => e.Id == userId).FirstOrDefaultAsync();
            if (userRecord == null)
            {
                return null;
            }
            using (var transaction = _authenUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    if (oldTokenInstanceId != null)
                    {
                        await _refreshTokenRepository.Query(x => x.UserId == userId && x.TokenInstanceId == oldTokenInstanceId)
                                                     .ExecuteDeleteAsync();
                    }
                    var salt = Crypto.GetSecureSalt();
                    await _refreshTokenRepository.InsertAsync(new UserRefreshToken
                    {
                        ExpiryDate = DateTime.Now.AddDays(14),
                        CreatedAt = DateTime.Now,
                        UserId = userId,
                        IpAddress = _currentUser.IpAddress,
                        DeviceName = _currentUser.DeviceName,
                        TokenInstanceId = tokenInstanceId,
                        TokenHash = Crypto.EncryptPassword(refreshToken, salt),
                        TokenSalt = Convert.ToBase64String(salt)
                    });
                    await _authenUnitOfWork.CompleteAsync(transaction: transaction);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                }
                finally
                {
                    if (!oldTokenInstanceId.IsNullOrWhiteSpace())
                    {
                        await _tokenManager.DeactivateInstanceAsync(oldTokenInstanceId);
                    }
                }
            }
            _logger.LogInformation("End: GenerateTokensAsync");
            return new Tuple<string, string>(accessToken, refreshToken);
        }

        public async Task<ValidateRefreshTokenResponse> ValidateRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest)
        {
            _logger.LogInformation("Begin: ValidateRefreshTokenAsync");
            var queryRefreshTokens = _refreshTokenRepository.Query(o => o.UserId == refreshTokenRequest.UserId
                                                                        && o.DeviceName == _currentUser.DeviceName
                                                                        && o.IpAddress == _currentUser.IpAddress);

            var refreshTokens = await queryRefreshTokens.ToListAsync();
            var response = new ValidateRefreshTokenResponse();
            if (!refreshTokens.Any())
            {
                response.IsSuccess = false;
                response.Error = new Error("Invalid session or user is already logged out", AppErrorCode.INVALID_GRANT);
                return response;
            }

            string ToPasswordHash(string token, string tokenSalt)
            {
                return Crypto.EncryptPassword(token, Convert.FromBase64String(tokenSalt));
            }
            //var refreshTokenToValidateHash = Crypto.EncryptPassword(refreshTokenRequest.RefreshToken, Convert.FromBase64String(refreshTokens.TokenSalt));
            var rfToken = refreshTokens.Where(x => x.TokenHash == ToPasswordHash(refreshTokenRequest.RefreshToken, x.TokenSalt)).FirstOrDefault();
            if (rfToken == null)
            {
                response.IsSuccess = false;
                response.Error = new Error("Invalid refresh token", AppErrorCode.INVALID_GRANT);
                return response;
            }
            if (rfToken.ExpiryDate < DateTime.Now)
            {
                response.IsSuccess = false;
                response.Error = new Error("Refresh token has expired", AppErrorCode.INVALID_GRANT);
                response.TokenInstanceId = rfToken.TokenInstanceId;
                return response;
            }
            response.IsSuccess = true;
            response.UserId = rfToken.UserId;
            response.TokenInstanceId = rfToken.TokenInstanceId;
            _logger.LogInformation("End: ValidateRefreshTokenAsync");
            return response;
        }
    }
}
