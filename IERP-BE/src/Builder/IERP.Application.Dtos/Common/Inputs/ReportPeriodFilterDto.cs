using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class ReportPeriodFilterDto : FilterDto
    {
        public string? Type { get; set; }

        public int? Year { get; set; }

        public string? BPCVersion { get; set; }
    }
}
