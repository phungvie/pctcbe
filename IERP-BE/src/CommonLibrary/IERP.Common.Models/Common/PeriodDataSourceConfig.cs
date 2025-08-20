using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;
using IERP.Core.Entities.Common;

namespace IERP.Common.Models.Common
{

    [Table("PeriodDataSourceConfigs", Schema = "cmn")]
    public class PeriodDataSourceConfig : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public int Year { get; set; }   

        [Column(TypeName = "date")]
        public DateTime? ReportDate { get; set; }

        public string? SourceType { get; set; }

        public string? Version { get; set; }

        public Guid ReportPeriodId { get; set; }

        [ForeignKey(nameof(ReportPeriodId))]
        public virtual ReportPeriod ReportPeriod { get; set; }
    }
}
