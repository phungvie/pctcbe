using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class NpsCriteriaUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public double QtyMin { get; set; }

        [Required]
        public double QtyMax { get; set; }

        [Required]
        public string Color { get; set; }
    }
}
