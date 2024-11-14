using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Identity
{

    [Table("Users", Schema = "idt")]
    public class ShortAppUser : IEntityBase<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public string Username { get; set; }

        public string? Email { get; set; }

        public string? FullName { get; set; }

        public string? DepartmentName { get; set; }
    }
}
