using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("Notifications", Schema = "cmn")]
    public class Notification : IEntityBase<Guid>, ISoftDeletableEntity, ICreatedDateAuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? CreatedAt { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? SendToUser { get; set; }

        public string? ModuleName { get; set; }

        public string? Message { get; set; }

        public string? RefId { get; set; }

        public string? RefNo { get; set; }

        public string? RefType { get; set; }

        public DateTime? RefDate { get; set; }

        public string? RefStatus { get; set; }

        public string? RefSearchKey { get; set; }

        public bool? IsRead { get; set; }
    }
}
