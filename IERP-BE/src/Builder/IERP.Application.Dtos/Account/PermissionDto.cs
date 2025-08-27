using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Account
{
	public class PermissionDto
	{
		public string module { get; set; } = "";
		public List<string> actions { get; set; } = new();
	}
}
