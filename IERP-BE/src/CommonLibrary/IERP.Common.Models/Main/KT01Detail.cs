using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("KT01Details", Schema = "main")]
    public class KT01Detail: IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string ContractNo {get; set;}
        public string ShoppingCenterNo {get; set;}
        // [JsonIgnore]
        public string? ShoppingCenterName {get; set;}
        // [JsonIgnore]
        public string Location {get; set;}
        // [JsonIgnore]
        public string? StoreName {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ElectricityOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ElectricityPrice {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? WaterOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? WaterPrice {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? COPChilerOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? COPChilerPrice {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? GasOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? GasPrice {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OtherEnergyOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OtherEnergyPrice {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CoefficientOfPlan {get; set;}
        

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}