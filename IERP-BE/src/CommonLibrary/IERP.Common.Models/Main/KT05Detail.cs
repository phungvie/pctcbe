using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("KT05Details", Schema = "main")]
    public class KT05Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public int? Year { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter))]
        public int? CompletedYear { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter))]
        public int? Month { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Discount { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CompletedAppendix { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
