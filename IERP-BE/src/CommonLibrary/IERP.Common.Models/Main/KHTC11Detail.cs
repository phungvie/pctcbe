using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Main
{
    [Table("KHTC11Details", Schema = "main")]
    public class KHTC11Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string ModelNo { get; set; }

        public string? ModelName { get; set; }

        public string CFCodeNo { get; set; }

        public string? CFCodeName { get; set; }

        public double? TaxPercent { get; set; }

        public double? NotTaxablePercent { get; set; }

        public Guid? CFCodeId { get; set; }

        [JsonIgnore]
        public Guid? TemplateUploadId { get; set; }
    }
}
