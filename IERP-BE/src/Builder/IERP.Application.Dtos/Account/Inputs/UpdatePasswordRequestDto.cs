using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UpdatePasswordRequestDto
    {
        [Required]
        public string OldPassword { get; set; }

        [Required]
        public string NewPassword { get; set; }
    }
}
