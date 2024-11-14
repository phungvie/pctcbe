using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class RatingCoefficientUpdateDto
    {
        [Required]
        public Guid Id { get; set; } 
        [Required]
        public string TargetNo { get; set; }
        [Required]
        public string TargetName { get; set; }
        [Required]
        public double RatingCoefficient { get; set; }
        [Required]
        public DateTime ApplyMonth { get; set; }
    }
}
