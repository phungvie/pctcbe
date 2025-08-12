using IERP.Common.EntityInterface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Common.Models.Identity
{
	[Table("Log", Schema = "idt")]
	public class Log : IEntityBase<Guid>, ISoftDeletableEntity, ICreatedDateAuditableEntity
	{
		[Key]
		public Guid Id { get; set; }
		public string? Path { get; set; }
		public string? Action { get; set; }
		public int? Status_code { get; set; }
		[Column("Time_call")]
		public DateTime? CreatedAt { get; set; }
		public bool IsDeleted { get ; set; }
	}
}
