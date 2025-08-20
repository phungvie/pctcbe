using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class MdTitleFilterDto
    {
        public string? SearchKey { get; set; }

        public bool? IsActive { get; set; }
    }
}
