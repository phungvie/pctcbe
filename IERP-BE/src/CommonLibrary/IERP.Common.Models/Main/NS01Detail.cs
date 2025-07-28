using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("NS01Details", Schema = "main")]
    public class NS01Detail : IEntityBase<Guid>, ISoftDeletableEntity, ICreatedAuditableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        public string? CostCenterNo { get; set; }
        public string? CostCenterName { get; set; }
        public string? STT { get; set; }
        public string? Format { get; set; } 

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RecruitmentPlan { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
