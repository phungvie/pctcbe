using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class UploadCashOutflowRequest
    {
        [Required]
        public Guid? ShoppingCentreId { get; set; }

        public string Type { get; set; }

        public UploadFileDto FileDto { get; set; }

        public Guid? PeriodId { get; set; }

        public Guid? AssignedTo { get; set; }
    }
}
