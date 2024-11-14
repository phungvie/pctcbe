using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class ExecuteSPHistoryFilterDto
    {
        public Guid ConfigProcessDataId { get; set; }

        public string? SearchKey { get; set; }
    }
}
