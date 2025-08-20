using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class UploadReportRequest
    {
        public string Type { get; set; }

        public UploadFileDto FileDto { get; set; }

        public Guid? PeriodId { get; set; }
        public DateTime? ApproveDate { get; set; }
        public Guid? ShoppingCenterId { get; set; }
    }
}
