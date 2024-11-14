using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Main
{
    [Table("DCDV03DetailQuestions", Schema = "main")]
    public class DCDV03DetailQuestion : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public string? Heading { get; set; }

        public string? QsGroup { get; set; }

        public int QuestionSortOrder { get; set; }

        public string? CustomerGroup { get; set; }

        public double? Value { get; set; }

        public Guid QuestionId { get; set; }

        public Guid DCDV03DetailId { get; set; }

        public int SortOrder { get; set; }

        public virtual DCDV03Detail DCDV03Detail { get; set; }
    }
}
