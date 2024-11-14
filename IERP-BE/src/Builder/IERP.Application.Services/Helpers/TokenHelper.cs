using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using IERP.Common.Dependency;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Security;

namespace IERP.Services.Helpers
{
    public class TokenHelper
    {
        private static readonly JwtIssuerOptions _jwtIssuerOptions = SingletonDependency<IOptions<JwtIssuerOptions>>.Instance.Value;

        public static async Task<(string TokenInstanceId, string AccessToken)> GenerateAccessToken(Guid userId)
        {
            var tokenInstanceId = StringExtensions.RandomString(39);
            var tokenHandler = new JwtSecurityTokenHandler();
            var claimsIdentity = new ClaimsIdentity(new[] {
                new Claim(ApiClaimTypes.UserId, userId.ToString()),
                new Claim(ApiClaimTypes.TokenInstanceId , $"{tokenInstanceId}" ),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Prn, Guid.NewGuid().ToString())
            });
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = claimsIdentity,
                Issuer = _jwtIssuerOptions.Issuer,
                Audience = _jwtIssuerOptions.Audience,
                Expires = DateTime.Now.AddMinutes(_jwtIssuerOptions.ExpirationInMinutes),
                SigningCredentials = _jwtIssuerOptions.SigningCredentials,
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            return (tokenInstanceId, await System.Threading.Tasks.Task.Run(() => tokenHandler.WriteToken(securityToken)));
        }

        public static async Task<string> GenerateRefreshToken()
        {
            var secureRandomBytes = new byte[128];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            await System.Threading.Tasks.Task.Run(() => randomNumberGenerator.GetBytes(secureRandomBytes));
            var refreshToken = Convert.ToBase64String(secureRandomBytes);
            return refreshToken;
        }
    }
}
