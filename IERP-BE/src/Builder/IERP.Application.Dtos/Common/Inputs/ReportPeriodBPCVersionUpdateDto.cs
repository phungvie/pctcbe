using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class ReportPeriodBPCVersionUpdateDto
    {
        public Guid Id { get; set; }

        public string BPCVersion { get; set; }
    }
}
