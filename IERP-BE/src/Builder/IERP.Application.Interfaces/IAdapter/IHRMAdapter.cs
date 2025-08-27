using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Interfaces.IAdapter
{
	public interface IHRMAdapter
	{
		Task<List<string>> GetRolesAsync(string accessToken, string username);
	}
}
