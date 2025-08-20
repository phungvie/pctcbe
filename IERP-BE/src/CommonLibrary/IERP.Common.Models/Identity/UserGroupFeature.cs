using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Identity.Entities.Identity
{
    [Table("UserGroupFeatures", Schema = "idt")]
    public class UserGroupFeature : IEntityBase
    {
        [Key, Column(Order = 0)]
        public Guid UserGroupId { get; set; }

        [Key, Column(Order = 1)]
        public Guid FeatureId { get; set; }

        public string? ViewPermission { get; set; }

        public string? CreatePermission { get; set; }

        public string? ManagerPermission { get; set; }

        public string? ApprovePermission { get; set; }

        public string? OtherPermission { get; set; }

        [ForeignKey(nameof(FeatureId))]
        public virtual Feature Feature { get; set; }

        [ForeignKey(nameof(UserGroupId))]
        public virtual UserGroup UserGroup { get; set; }
    }
}
