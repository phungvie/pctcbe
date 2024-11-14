using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Identity.Entities.Identity
{
    [Table("Features", Schema = "idt")]
    public class Feature : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public byte SortOrder { get; set; }

        public Guid ModuleId { get; set; }

        [ForeignKey(nameof(ModuleId))]
        public virtual Module Module { get; set; }
    }
}
