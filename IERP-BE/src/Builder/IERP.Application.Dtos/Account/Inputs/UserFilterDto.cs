using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserFilterDto : FilterDto
    {
        public string? Status { get; set; }

        public Guid? UserGroupId { get; set; }
    }
}
