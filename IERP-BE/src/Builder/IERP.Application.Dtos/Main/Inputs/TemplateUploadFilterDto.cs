using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class TemplateUploadFilterDto : FilterDto
    {
        [Required]
        public string Type { get; set; }

        public Guid? ReportPeriodId { get; set; }

        public string? Status { get; set; }
        public DateTime? ApproveDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ConfirmedBy { get; set; }
        public Guid? ShoppingCenterId { get; set; }
    }
}
