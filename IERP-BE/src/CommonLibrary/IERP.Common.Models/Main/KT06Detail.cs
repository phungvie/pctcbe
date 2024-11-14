using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{

    [Table("KT06Details", Schema = "main")]
    public class KT06Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter))]
        public int? RowIndex { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        public string? BCQTCode { get; set; }

        public string? QuotaType { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? AdjustArea { get; set; }

        public string? Note { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
