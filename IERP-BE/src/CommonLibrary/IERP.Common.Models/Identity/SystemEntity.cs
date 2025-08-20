using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;
using IERP.Core.Entities.Identity;

namespace IERP.Core.Entities.Identity
{
	[Table("[System]", Schema = "idt")]
	public class SystemEntity : IEntityBase<Guid>, ISoftDeletableEntity
	{
		[Key]
		public Guid Id { get; set; }
		public string Code { get; set; }
		public string Name { get; set; }
		public ICollection<AppUser> AppUsers { get; set; }
		public bool IsDeleted { get ; set; }
	}
}
