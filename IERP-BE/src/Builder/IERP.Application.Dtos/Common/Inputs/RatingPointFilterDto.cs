using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class RatingPointFilterDto : FilterDto
    {
        public string? Type { get; set; }

        public string? Status { get; set; }
    }
}
