using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("Questions", Schema = "cmn")]
    public class Question : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string? No { get; set; }

        public string? Heading { get; set; }

        public string? QsGroup { get; set; }

        public string? CustomerGroup { get; set; }

        public string? Status { get; set; }

        public bool? IsActive { get; set; }

        public int SortOrder { get; set; }
        public string? Department { get; set; }
    }
}
