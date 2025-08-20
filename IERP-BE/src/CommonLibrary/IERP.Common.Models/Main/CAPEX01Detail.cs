using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("CAPEX01Details", Schema = "main")]
    public class CAPEX01Detail: IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }
        // [JsonIgnore]
        public string ShoppingCenterNo {get; set;}
        // [JsonIgnore]
        public string? ShoppingCenterName {get; set;}
      
        public string? BudgetGroup {get; set;}
        public string? Department {get; set;}
        public string? ImplementContent {get; set;}
        public string? BrowsingStatus {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OptimizedCost {get; set;}
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? ImplementDate { get; set; }
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? CompletionDate { get; set; }

        public string? ProgressEvaluation {get; set;}
        public string? CausesOrSuggestions {get; set;}
        public string? CauseGroup {get; set;}
        public string? ContinueDepartment{get; set;}
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? ProposedCompletedDate { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}