using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class UserGroupCreateDto
    {
        [Required]
        public string Name { get; set; }

        public bool? IsAdmin { get; set; } = false;

        public IEnumerable<ModuleDto> Modules { get; set; }
    }
}
