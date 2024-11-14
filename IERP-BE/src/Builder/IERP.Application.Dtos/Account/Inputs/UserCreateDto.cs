using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserCreateDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

        [Required]
        public Guid UserGroupId { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? DepartmentName { get; set; }

        public string? Description { get; set; }

        public string? AvatarType { get; set; }
    }
}
