using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common
{
    public class TypeOfActivityDetailDto
    {
        public Guid Id { get; set; }

        public string ActionName { get; set; }

        public int? SortOrder { get; set; }
    }
}
