using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;
using IERP.Common.Models.Identity;
using IERP.Core.Entities.Common;

namespace IERP.Core.Entities.Main
{
    [Table("TemplateUploads", Schema = "main")]
    public class TemplateUpload : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string? Type { get; set; }

        public string Name { get; set; }

        public string? Version { get; set; }

        public string? FileUrl { get; set; }

        public string Status { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        public Guid? ConfirmedBy { get; set; }

        public Guid? ReportPeriodId { get; set; }

        public Guid? AssignedBy { get; set; }

        public Guid? ShoppingCentreId { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual ShortAppUser? UserCreated { get; set; }

        [ForeignKey(nameof(ConfirmedBy))]
        public virtual ShortAppUser? UserConfirmed { get; set; }

        [ForeignKey(nameof(ReportPeriodId))]
        public virtual ReportPeriod? Period { get; set; }

        [ForeignKey(nameof(ShoppingCentreId))]
        public virtual ShoppingCentre? ShoppingCentre { get; set; }

        public DateTime? ApproveDate { get; set; }

		public DateTime? ExpiryDate { get; set; }
	}
}
