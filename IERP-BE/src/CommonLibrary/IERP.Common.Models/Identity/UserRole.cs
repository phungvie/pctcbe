using IERP.Common.EntityInterface;
using IERP.Core.Entities.Identity;
using IERP.Identity.Entities.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Common.Models.Identity
{
    //using System;

    // Entity cho bảng trung gian 'user_role'
    [Table("user_role", Schema = "idt")]
    public class UserRole : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; } // Khóa chính của bảng trung gian

        // Khóa ngoại
        //[Column("FK_UserId")]
        public Guid? UserId { get; set; }
        //[Column("FK_RoleId")]
        public Guid? RoleId { get; set; }

        // Thuộc tính điều hướng trỏ về hai phía của mối quan hệ
        [ForeignKey(nameof(UserId))]
        public virtual AppUser? User { get; set; }
        [ForeignKey(nameof(RoleId))]
        public virtual Role? Role { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }
    }
}
