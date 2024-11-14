using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Main
{
    [Table("KT09Details", Schema = "main")]
    public class KT09Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public int RowIndex { get; set; }

        public string? CostCtr { get; set; }

        public string? Description { get; set; }

        public string? CostCenterGroup { get; set; }

        public string? CostCenterGroupName { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? CostCenterId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
