using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Account
{
    public class UserInfoDto
    {
        public string id { get; set; }
        public string user_code { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string org_id { get; set; }
        public string org_name { get; set; }
        public List<string> roles { get; set; }
    }
}
