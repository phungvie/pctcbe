using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class IndustryQuitRatioUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public double? Ratio { get; set; }
    }
}
