namespace IERP.Application.Dtos.Common
{
    public class NotificationDto
    {
        public Guid Id { get; set; }

        public long? CreatedAt { get; set; }

        public long? ModifiedAt { get; set; }

        public Guid? SendToUser { get; set; }

        public string? ModuleName { get; set; }

        public string? Message { get; set; }

        public string? RefId { get; set; }

        public string? RefNo { get; set; }

        public string? RefType { get; set; }

        public long? RefDate { get; set; }

        public string? RefStatus { get; set; }

        public string? RefSearchKey { get; set; }

        public bool? IsRead { get; set; }
    }
}
