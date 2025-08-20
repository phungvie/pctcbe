using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class MdTitleDto
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }

        public string? Heading { get; set; }
    }
}
