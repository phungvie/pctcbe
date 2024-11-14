using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class ShoppingCentreUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string ScGroup { get; set; }

        [Required]
        public long? OpeningDate { get; set; }

        [Required]
        public string OpeningGroup { get; set; }

        [Required]
        public string Region { get; set; }

        public double? EntertainmentArea { get; set; }

        public int? ReportOrder { get; set; }
        public string? CameraSiteCode { get; set; }
    }
}
