using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;
using IERP.Core.Entities.Identity;

namespace IERP.Identity.Entities.Identity
{
    [Table("UserRefreshTokens", Schema = "idt")]
    public class UserRefreshToken : IEntityBase<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string? IpAddress { get; set; }

        public string? DeviceName { get; set; }

        public string? TokenInstanceId { get; set; }

        public string? TokenHash { get; set; }

        public string? TokenSalt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiryDate { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual AppUser User { get; set; }
    }
}
