using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class VH02FootfallOverviewFilterDto : FilterDto
    {

        public long? FromDate { get; set; }

        public long? ToDate { get; set; }

        public string? Status { get; set; }
    }
}
