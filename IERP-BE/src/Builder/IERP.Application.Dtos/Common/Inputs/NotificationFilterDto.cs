namespace IERP.Application.Dtos.Common.Inputs
{
    public class NotificationFilterDto
    {
        public Guid UserId { get; set; }

        public bool? IsRead { get; set; }
    }
}
