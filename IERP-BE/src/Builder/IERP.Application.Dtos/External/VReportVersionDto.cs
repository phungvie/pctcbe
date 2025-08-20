using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.External
{
    public class VReportVersionDto
    {
        public string? ReportDate { get; set; }

        public string? ReportType { get; set; }

        public string? ReportVersion { get; set; }
    }
}
