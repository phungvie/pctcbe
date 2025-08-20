using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("RatingPoints", Schema = "cmn")]
    public class RatingPoint : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public int? Rate { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        public bool? IsActive { get; set; }
    }
}
