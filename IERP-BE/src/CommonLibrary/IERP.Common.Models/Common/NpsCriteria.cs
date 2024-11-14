using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("NpsCriterias", Schema = "cmn")]
    public class NpsCriteria : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string? Name { get; set; }

        public double? QtyMin { get; set; }

        public double? QtyMax { get; set; }

        public string? Color { get; set; }

        public string Status { get; set; }

        public bool? IsActive { get; set; }
    }
}
