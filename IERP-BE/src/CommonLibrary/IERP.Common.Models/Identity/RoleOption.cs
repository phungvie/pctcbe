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
    //using System.Collections.Generic;

    [Table("role_option", Schema = "idt")]
    public class RoleOption : IFullEntity<Guid>
    {
        /// <summary>
        /// Khóa chính của RoleOption.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Mã định danh của RoleOption.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên của RoleOption.
        /// </summary>
        public string Name { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }

        /// <summary>
        /// Thuộc tính điều hướng cho mối quan hệ nhiều-nhiều với Role.
        /// </summary>
        public virtual ICollection<RoleRoleOption>? RoleRoleOptions { get; set; } = new HashSet<RoleRoleOption>();
    }
}
