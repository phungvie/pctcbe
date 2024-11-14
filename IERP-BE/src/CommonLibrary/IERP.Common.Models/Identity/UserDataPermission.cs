using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Identity
{
    [Table("UserDataPermissions", Schema = "idt")]
    public class UserDataPermission : IEntityBase<Guid>, ICreatedDateAuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid UserId { get; set; }

        public Guid ShoppingCentreId { get; set; }
    }
}
