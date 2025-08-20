using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IERP.Application.Interfaces.Common;
using IERP.Common.Dependency;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Runtime.Security;
using IERP.Common.Runtime.Session;

namespace IERP.Application.Services.Hubs
{
    public class NotificationHub : Hub<INotificationHub>
    {
        private readonly IConnectionManager _connectionManager;

        private readonly IApiSession _currentUser;

        private static readonly JwtIssuerOptions _appSettings = SingletonDependency<IOptions<JwtIssuerOptions>>.Instance.Value;

        public NotificationHub(
            IConnectionManager connectionManager,
            IApiSession currentUser)
        {
            _connectionManager = connectionManager;
            _currentUser = currentUser;
        }

        public string GetConnectionId()
        {
            var httpContext = this.Context.GetHttpContext();
            var tokenHandler = new JwtSecurityTokenHandler();
            var secretKey = _appSettings.JwtKey;
            SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey));
            var authToken = httpContext.Request.Query["access_token"].ToString();
            SecurityToken validatedToken;
            try
            {
                ClaimsPrincipal principal = tokenHandler.ValidateToken(authToken.Replace("Bearer ", ""), _appSettings.TokenValidationParameters, out validatedToken);
                var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == ApiClaimTypes.UserId);
                Guid.TryParse(userIdClaim.Value, out Guid userId);
                if (httpContext != null)
                {

                    _connectionManager.KeepUserConnection(userId, Context.ConnectionId);
                }
            }
            catch (Exception e)
            {
                throw new BusinessException("Invalid Token. User is not allowed with the feature.", AppErrorCode.INVALID_TOKEN);
            }
            return Context.ConnectionId;
        }

        public async override Task OnDisconnectedAsync(Exception exception)
        {
            _connectionManager.RemoveUserConnection(Context.ConnectionId);
            var value = await Task.FromResult(0);
        }

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }
    }
}
