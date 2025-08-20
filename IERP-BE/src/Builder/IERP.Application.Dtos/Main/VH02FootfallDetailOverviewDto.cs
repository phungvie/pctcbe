using IERP.Application.Dtos.Common;

namespace IERP.Application.Dtos.Main
{
    public class VH02FootfallDetailOverviewDto
    {
        public ShoppingCentreDto ShoppingCentre { get; set; }

        public VH02FootfallDetailOverviewItemDto[] Dates { get; set; }

    }
}
