using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("SA02Details", Schema = "main")]
    public class SA02Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string? RowIndex { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedMonthArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedMonthRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedMonthAccumulatedArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedMonthAccumulatedRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedYearArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarriedYearRevenue { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedMonthArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedMonthRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedMonthAccumulatedArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedMonthAccumulatedRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedYearArea { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? PlannedYearRevenue { get; set; }
        public string? AccountableBy { get; set; }
        public string? Project { get; set; }
        public string? OpeningDay { get; set; }
        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }

}
