using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Account
{
	public class SimplifiedTokenDto
	{
		public string iss { get; set; } = "";
		public string sub { get; set; } = "";
		public string user_code { get; set; } = "";
		public string preferred_username { get; set; } = "";
		public string email { get; set; } = "";
		public List<string> roles { get; set; } = new();
		public string org_id { get; set; } = "";
		public string system { get; set; } = "";
		public long iat { get; set; }
		public long exp { get; set; }
	}
}
