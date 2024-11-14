using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("HK01Details", Schema = "main")]
    public class HK01Detail: IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? HouseholdWasteKg {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? HazardousWasteKg {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? HazardousWasteRevenue {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? RecycledWasteKg {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? RecyclableRevenue {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? PlasticBagKg {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? MouseTraps {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]   
        public double? InsecticideAreaMeter {get; set;}
        public double? RevenueOfLeaseForTrashBasket {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        
        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}