using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class NpsCriteriaCreateDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public double QtyMin { get; set; }

        [Required]
        public double QtyMax { get; set; }

        [Required]
        public string Color { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
