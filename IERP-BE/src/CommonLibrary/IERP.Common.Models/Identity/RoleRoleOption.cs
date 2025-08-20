using IERP.Common.EntityInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Common.Models.Identity
{
    //using System;
    [Table("role_role_option", Schema = "idt")]
    public class RoleRoleOption : IFullEntity<Guid>
    {
        /// <summary>
        /// Khóa chính của bảng trung gian.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Khóa ngoại tham chiếu đến Role.
        /// </summary>
        //[Column("FK_RoleId")]
        public Guid? RoleId { get; set; }


        /// <summary>
        /// Khóa ngoại tham chiếu đến RoleOption.
        /// </summary>
        //[Column("FK_RoleOptionId")]
        public Guid? RoleOptionId { get; set; }

        // --- Thuộc tính điều hướng ---

        /// <summary>
        /// Tham chiếu đến thực thể Role.
        /// </summary>
        [ForeignKey(nameof(RoleId))]
        public virtual Role Role { get; set; }

        /// <summary>
        /// Tham chiếu đến thực thể RoleOption.
        /// </summary>
        [ForeignKey(nameof(RoleOptionId))]
        public virtual RoleOption RoleOption { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }
    }

}
