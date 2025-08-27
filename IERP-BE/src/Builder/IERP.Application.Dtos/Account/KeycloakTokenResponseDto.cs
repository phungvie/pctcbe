using IERP.Common.Enums;

namespace IERP.Application.Dtos.Account
{
    public class KeycloakTokenResponseDto
    {
        public string access_token { get; set; } = "";
        public int expires_in { get; set; }
		public int refresh_expires_in { get; set; }
        public string refresh_token { get; set; } = "";
        public string token_type { get; set; } = "";
		public List<string> roles { get; set; } = new();
		public string scope { get; set; } = "";
        public string system { get; set; }
        public UserInfoDto user { get; set; }

    }
}
