using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Account.Inputs
{
    public class TicketCreateDto
    {
        [Required]
        public string TicketType { get; set; }
        public string? VehicleType { get; set; }
    }
}
