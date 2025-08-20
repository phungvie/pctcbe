using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("CN04Details", Schema = "main")]
    public class CN04Detail: IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string ShoppingCenterName {get; set;}
        // [JsonIgnore]
        public string? StaffManager {get; set;}
        // [JsonIgnore]
        public string? ChainNo {get; set;}
        // [JsonIgnore]
        public string? CustomerNo {get; set;}
        // [JsonIgnore]
        public string? CustomerName {get; set;}
        // [JsonIgnore]
        public string? ContractNo {get; set;}
        // [JsonIgnore]
        public string Location {get; set;}
        // [JsonIgnore]
        public string? StoreName {get; set;}
        // [JsonIgnore]
        public string? ContractStatus {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OldTargetDebt {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? NewTargetDebt {get; set;}
        // [JsonIgnore]
        public string? ContractType {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]    
        public double? SumOfMonth {get; set;}
        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}