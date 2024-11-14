using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class PeriodDataSoureConfigDto
    {
        public Guid? Id { get; set; }

        public int Year { get; set; }

        public string? ReportDate { get; set; }

        public string? SourceType { get; set; }

        public string? Version { get; set; }
    }
}
