using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("IndustryQuitRatios", Schema = "cmn")]
    public class IndustryQuitRatio : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public double? Ratio { get; set; }

        public Guid? ReportPeriodId { get; set; }

        [ForeignKey(nameof(ReportPeriodId))]
        public virtual ReportPeriod ReportPeriod { get; set; }
    }
}
