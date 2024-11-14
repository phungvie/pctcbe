namespace IERP.Application.Dtos.Common.Inputs
{
    public class NotificationCreateDto
    {
        public Guid? CreatedBy { get; set; }

        public string? ModuleName { get; set; }

        public string? Message { get; set; }

        public string? RefId { get; set; }

        public string? RefNo { get; set; }

        public string? RefType { get; set; }

        public DateTime? RefDate { get; set; }

        public string? RefStatus { get; set; }

        public string? RefSearchKey { get; set; }
        public Guid? ShoppingCenterId { get; set; }
    }
}
