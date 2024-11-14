using System.Text.Json.Serialization;

namespace IERP.Application.Dtos.Account
{
    public class JwtTokenResultDto
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public Guid UserId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string? UserName { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string? FullName { get; set; }

        public bool? HasRequireChangePassword { get; set; }

        public string? WarningCode { get; set; }
    }
}
