using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;
using IERP.Core.Entities.Identity;

namespace IERP.Common.Models.Common
{
    [Table("Companies", Schema = "cmn")]
    public class Company : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string No { get; set; }

        public string Name { get; set; }

        public string? Code { get; set; }

		public int? SortOrder { get; set; }
	}
}
