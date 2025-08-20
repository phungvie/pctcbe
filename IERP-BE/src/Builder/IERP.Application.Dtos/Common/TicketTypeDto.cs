using IERP.Application.Dtos.Shared;

namespace IERP.Application.Dtos.Common
{
    public class TicketTypeDto
    {
        public Guid Id { get; set; }

        public string TicketType { get; set; }

        public string? VehicleType { get; set; }
    }
}
