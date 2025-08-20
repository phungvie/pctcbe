using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;
using IERP.Common.Constants;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Security;

namespace IERP.Common.Runtime.Session
{
    public class ApiSession : IApiSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClaimsPrincipal Principal => _httpContextAccessor.HttpContext?.User;

        public ApiSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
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

        public string FullName
        {
            get { return Principal?.Claims.FirstOrDefault(c => c.Type == ApiClaimTypes.FullName)?.Value; }
        }

        public string IpAddress
        {
            get
            {
                string idAddress = string.Empty;
                IPAddress ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress;
                if (ip != null)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                    {
                        ip = Dns.GetHostEntry(ip).AddressList.First(x => x.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                    }
                    idAddress = ip.ToString();
                }
                return idAddress;
            }
        }

        public string DeviceName
        {
            get
            {
                return _httpContextAccessor.HttpContext.Request.Headers["User-Agent"].ToString();
            }
        }

        public TimeZoneInfo TimeZone
        {
            get
            {
                var timezoneId = _httpContextAccessor.HttpContext.Request.Headers["HTTP_X_TIMEZONE"].ToString();
                if (timezoneId.IsNullOrWhiteSpace())
                    timezoneId = CommonConstants.DefaultTimeZoneId;
                return TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            }
        }
    }
}
