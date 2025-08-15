using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;
using IERP.Core.Entities.Identity;

namespace IERP.Identity.Entities.Identity
{
    [Table("UserGroups", Schema = "idt")] 
    public class UserGroup : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public bool IsAdmin { get; set; } = false;

        public ICollection<AppUser> AppUsers { get; set; }

        [NotMapped]
        public int NumberOfChildren
        {
            get { return this.AppUsers.Count(); }
        }
    }
}





