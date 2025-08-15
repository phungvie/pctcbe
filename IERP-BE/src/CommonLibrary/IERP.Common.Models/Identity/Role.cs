using IERP.Common.EntityInterface;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IERP.Common.Models.Identity
{
    /// <summary>
    /// Đại diện cho một vai trò trong hệ thống.
    /// </summary>
    //using System;
    //using System.Collections.Generic;
    [Table("role", Schema = "idt")]
    public class Role : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Mã định danh của Role.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên của Role.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Khóa ngoại tham chiếu đến System.
        /// </summary>
        public Guid? SystemId { get; set; }

        /// <summary>
        /// Khóa ngoại tham chiếu đến Company.
        /// </summary>
        public Guid? CompanyId { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }

        /// <summary>
        /// Thuộc tính điều hướng cho mối quan hệ nhiều-nhiều với RoleOption.
        /// </summary>
        public virtual ICollection<RoleRoleOption>? RoleRoleOptions { get; set; } = new HashSet<RoleRoleOption>();
    }
}
