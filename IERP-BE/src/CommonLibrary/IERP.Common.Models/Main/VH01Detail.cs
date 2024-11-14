using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("VH01Details", Schema = "main")]
    public class VH01Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalPoint { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalPointHK { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalPointSecurity { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalPointTechnical  { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalIssue { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalIssueOfHK { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalIssueOfSecurity { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalIssueOfTechnical { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalRatioFix { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalRatioFixOfHK { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalRatioFixOfSecurity { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TotalRatioFixOfTechnical { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
