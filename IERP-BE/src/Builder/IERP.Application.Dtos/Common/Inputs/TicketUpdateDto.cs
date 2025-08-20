using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class TicketUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string TicketType { get; set; }
        public string? VehicleType { get; set; }
    }
}
