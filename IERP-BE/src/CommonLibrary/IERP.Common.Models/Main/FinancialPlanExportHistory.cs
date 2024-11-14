using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;
using IERP.Common.Models.Identity;

namespace IERP.Common.Models.Main
{
    [Table("FinancialPlanExportHistories", Schema = "main")]
    public class FinancialPlanExportHistory : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string Name { get; set; }

        [Column(TypeName = "date")]
        public DateTime ReportDate { get; set; }

        public int BeginYear { get; set; }

        public int EndYear { get; set; }

        public string? Version { get; set; }

        public string? FileUrl { get; set; }

        public string Status { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        public Guid? ConfirmedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public Guid? ApprovedBy { get; set; }

        public string? ExecutionKey { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual ShortAppUser? UserCreated { get; set; }

        [ForeignKey(nameof(ConfirmedBy))]
        public virtual ShortAppUser? UserConfirmed { get; set; }

        [ForeignKey(nameof(ApprovedBy))]
        public virtual ShortAppUser? UserApproved { get; set; }
    }
}
