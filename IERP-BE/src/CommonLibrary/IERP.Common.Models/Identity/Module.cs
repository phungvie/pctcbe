using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Identity.Entities.Identity
{
    [Table("Modules", Schema = "idt")]
    public class Module : IEntityBase<Guid>, ISoftDeletableEntity
    {
        public Module()
        {
            Features = new HashSet<Feature>();
        }

        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public byte SortOrder { get; set; }

        public virtual ICollection<Feature> Features { get; set; }
    }
}
