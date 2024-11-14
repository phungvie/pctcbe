using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public Guid UserGroupId { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? DepartmentName { get; set; }

        public string? Description { get; set; }

        public string? AvatarType { get; set; }
    }
}
