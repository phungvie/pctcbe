using IERP.Common.EntityInterface;
using System.ComponentModel.DataAnnotations.Schema;

namespace IERP.Core.Entities.Identity
{
    [Table("UserInfo", Schema = "idt")]
    public class UserInfo : IFullEntity<Guid>
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        public DateTime? Birthday { get; set; }

        public byte? Age { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
