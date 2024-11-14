using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserUserDataPermissionInputDto
    {
        [Required]
        public Guid UserId { get; set; }

        public ICollection<Guid> ShoppingCentreIds { get; set; }
    }
}
