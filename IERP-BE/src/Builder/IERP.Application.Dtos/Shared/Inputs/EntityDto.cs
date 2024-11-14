using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Shared.Inputs
{
    public class EntityDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
