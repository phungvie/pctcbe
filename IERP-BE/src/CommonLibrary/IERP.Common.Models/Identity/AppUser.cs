using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;
using IERP.Identity.Entities.Identity;

namespace IERP.Core.Entities.Identity
{
    [Table("Users", Schema = "idt")]
    [Index(nameof(Username), Name = "Nidx_User_Username", IsUnique = true)]
    public class AppUser : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string PasswordSalt { get; set; }

        public string? Email { get; set; }

        public string? DepartmentName { get; set; }

        public string? FullName { get; set; }

        public string? Status { get; set; }

        public string? Description { get; set; }

        public string? AvatarType { get; set; }

        public DateTime? ActivatedAt { get; set; }

        [Column("FK_UserGroupId")]
        public Guid UserGroupId { get; set; }

        public bool? HasRequireChangePassword { get; set; }

        public int AccessFailedCount { get; set; }

        public DateTime? RequireChangePasswordDate { get; set; }

        [ForeignKey(nameof(UserGroupId))]
        public UserGroup UserGroup { get; set; }

        [Column("FK_SystemId")]
        public Guid? SystemId { get; set; }

        [ForeignKey(nameof(SystemId))]
        public SystemEntity SystemEntity { get; set; }

        [Column("FK_MdTitleId")]
        public Guid? MdTitleId { get; set; }

        [ForeignKey(nameof(MdTitleId))]
        public MdTitle? MdTitle { get; set; }

        [Column("FK_UserInfoId")]
        public Guid? UserInfoId { get; set; }

        [ForeignKey(nameof(UserInfoId))]
        public UserInfo? UserInfo { get; set; }

        public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; }
    }
}
