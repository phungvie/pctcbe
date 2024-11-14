using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserGroupUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool? IsAdmin { get; set; } = false;

        public IEnumerable<ModuleDto> Modules { get; set; }
    }
}
