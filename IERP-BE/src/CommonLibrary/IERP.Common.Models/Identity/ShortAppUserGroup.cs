using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Identity
{
    [Table("UserGroups", Schema = "idt")]
    public class ShortAppUserGroup : IEntityBase<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public bool IsAdmin { get; set; } = false;
    }
}
