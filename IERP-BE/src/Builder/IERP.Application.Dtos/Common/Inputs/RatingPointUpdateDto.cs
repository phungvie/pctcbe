using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class RatingPointUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public int Rate { get; set; }

        [Required]
        public string Type { get; set; }
    }
}
