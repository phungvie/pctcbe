using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("ReportPeriods", Schema = "cmn")]
    public class ReportPeriod : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public int Year { get; set; }

        public int? Month { get; set; }

        public string? BPCVersion { get; set; }

        public string Status { get; set; }

        public string FinancialPlanStatus { get; set; }
        public string OperationalManagementStatus { get; set; }
        public string EstimateBusinessResultStatus { get; set; }

    }
}
