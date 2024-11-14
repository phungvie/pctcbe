using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("UKQKD05Details", Schema = "main")]
    public class UKQKD05Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }
        public string? ProjectName { get; set; }
  
        public string? BusinessResultNo { get; set; }
        public string? BusinessResultName { get; set; }

         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? January { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? February { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? March { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? April { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? May { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? June { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? July { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? August { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? September { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? October { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? November { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? December { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Total { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
