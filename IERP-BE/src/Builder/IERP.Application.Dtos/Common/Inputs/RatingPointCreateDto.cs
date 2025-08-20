using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class RatingPointCreateDto
    {
        [Required]
        public int Rate { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
