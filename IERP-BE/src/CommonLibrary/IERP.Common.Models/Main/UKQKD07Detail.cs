using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("UKQKD07Details", Schema = "main")]
    public class UKQKD07Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

  
        public string? BusinessResultNo { get; set; }
        public string? BusinessResultName { get; set; }

         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan01 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan02 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan03 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan04 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan05 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan06 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan07 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan08 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan09 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan10 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan11 { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BudgetPlan12 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate01 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate02 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate03 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate04 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate05 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate06 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate07 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate08 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate09 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate10 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate11 { get; set; }
         [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? Estimate12 { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
