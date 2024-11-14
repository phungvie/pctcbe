using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Main
{
    [Table("KHTC06Details", Schema = "main")]
    public class KHTC06Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string CFCodeNo { get; set; }

        public string CFCodeName { get; set; }

        public string? InputParamMethod { get; set; }

        public string? CompanyNo { get; set; }

        public Guid? CFCodeId { get; set; }

        public Guid? CompanyId { get; set; }

        public DateTime? MonthOfYear { get; set; }

        public double? Amount { get; set; }

        [JsonIgnore]
        public Guid? TemplateUploadId { get; set; }
    }
}
