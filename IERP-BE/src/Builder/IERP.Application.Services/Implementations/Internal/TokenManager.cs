using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;
using IERP.Application.Interfaces.Internal;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Security;
using IERP.Common.Runtime.Session;
using IERP.Identity.Entities.Identity;

namespace IERP.Services.Implementations.Internal
{
    public class TokenManager : ITokenManager
    {
        private readonly JwtIssuerOptions _jwtOptions;

        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly IRedisCacheProvider _redisCacheProvider;

        public ClaimsPrincipal Principal => _httpContextAccessor.HttpContext?.User;

        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;

        private IRepository<UserRefreshToken> _refreshTokenRepository => _authenUnitOfWork.GetRepository<UserRefreshToken>();

        public TokenManager(
            IHttpContextAccessor httpContextAccessor,
            IOptions<JwtIssuerOptions> jwtOptions,
            IUnitOfWork<AuthDbContext> authenUnitOfWork,
            IRedisCacheProvider redisCacheProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            _jwtOptions = jwtOptions.Value;
            _redisCacheProvider = redisCacheProvider;
            _authenUnitOfWork = authenUnitOfWork;
        }

        public async Task<bool> IsCurrentActiveToken() => await IsActiveAsync(GetCurrentAsync());

        public async Task<bool> IsActiveAsync(string token)
        {
            if (_tokenInstanceId.IsNullOrWhiteSpace())
                return !(await _redisCacheProvider.KeyExistsAsync(GetKey(token)));
            else
                return !(await _redisCacheProvider.KeyExistsAsync(GetKey(token)) || await _redisCacheProvider.KeyExistsAsync(GetTokenInstanceKey(_tokenInstanceId)));
        }

        private static string GetKey(string token) => $"tokens:{token}:deactivated";

        private static string GetTokenInstanceKey(string token) => $"tokens_instance:{token}:deactivated";

        private string GetCurrentAsync()
        {
            var authorizationHeader = _httpContextAccessor.HttpContext.Request.Headers["authorization"];
            return authorizationHeader == StringValues.Empty ? string.Empty : authorizationHeader.Single().Split(" ").Last();
        }

        public async Task DeactivateAsync(string token)
            => await _redisCacheProvider.SetAsync(GetKey(token),
                " ", new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_jwtOptions.ExpirationInMinutes)
                });

        public async Task DeactivateAsync()
        {
            try
            {
                await DeactivateAsync(GetCurrentAsync());
                await _refreshTokenRepository.Query(x => x.UserId == _userId && x.TokenInstanceId == _tokenInstanceId)
                                             .ExecuteDeleteAsync();
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task DeactivateInstanceAsync(string tokenInstanceId)
            => await _redisCacheProvider.SetAsync(GetTokenInstanceKey(tokenInstanceId),
                " ", new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_jwtOptions.ExpirationInMinutes)
                });

        private string? _tokenInstanceId => Principal?.Claims.FirstOrDefault(c => c.Type == ApiClaimTypes.TokenInstanceId)?.Value;

        private Guid? _userId
        {
            get
            {
                var userIdClaim = Principal?.Claims.FirstOrDefault(c => c.Type == ApiClaimTypes.UserId);
                if (!string.IsNullOrEmpty(userIdClaim?.Value))
                {
                    Guid.TryParse(userIdClaim.Value, out Guid userId);
                    return userId;
                }
                return null;
            }
        }
    }
}
