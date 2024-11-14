using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.External
{
    [Keyless]
    public class VReportVersion : IEntityBase
    {
        [Column(name: "REPORT_DATE", TypeName = "date")]
        public DateTime ReportDate { get; set; }

        [Column("SOURCE_DATA")]
        public string? ReportType { get; set; }

        [Column("VERSION")]
        public string? ReportVersion { get; set; }
    }
}
