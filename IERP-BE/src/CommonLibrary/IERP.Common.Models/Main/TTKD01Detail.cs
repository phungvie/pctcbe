using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("TTKD1Details", Schema = "main")]
    public class TTKD1Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string? TenantType { get; set; }

        public string Business { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double BestRating { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double GoodRating { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double MediumRating { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double LowRating { get; set; }
        public string? Note { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
