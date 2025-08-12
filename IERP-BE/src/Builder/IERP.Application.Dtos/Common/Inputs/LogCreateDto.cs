using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
	public class LogCreateDto
	{
		public string? Path { get; set; }
		public string? Action { get; set; }
		public int? StatusCode { get; set; }
	}
}
