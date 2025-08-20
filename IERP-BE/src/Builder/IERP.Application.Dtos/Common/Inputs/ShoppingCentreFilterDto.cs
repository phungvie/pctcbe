using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class ShoppingCentreFilterDto : FilterDto
    {
        public long? OpeningFromDate { get; set; }

        public long? OpeningToDate { get; set; }

        public Guid? UserId { get; set; }
    }
}
