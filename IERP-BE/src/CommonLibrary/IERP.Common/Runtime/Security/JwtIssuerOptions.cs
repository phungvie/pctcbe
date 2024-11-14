using Microsoft.IdentityModel.Tokens;

namespace IERP.Common.Runtime.Security
{
    public class JwtIssuerOptions
    {
        public string Issuer { get; set; }

        public string Audience { get; set; }

        public DateTime IssuedAt { get; set; }

        public TimeSpan ValidFor { get; set; } = TimeSpan.FromDays(30);

        public int ExpirationInMinutes { get; set; }

        public string JwtKey { get; set; }

        public Func<Task<string>> JtiGenerator => () => Task.FromResult(Guid.NewGuid().ToString());

        public SigningCredentials SigningCredentials { get; set; }

        public TokenValidationParameters TokenValidationParameters { get; set; }
    }
}
