using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Main
{
    [Table("KHTC12Details", Schema = "main")]
    public class KHTC12Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string TargetNo { get; set; }

        public string TargetName { get; set; }

        public int Year { get; set; }

        public double? Amount { get; set; }

        [JsonIgnore]
        public Guid? TemplateUploadId { get; set; }
    }
}
