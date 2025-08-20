using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("HK02Details", Schema = "main")]
    public class HK02Detail: IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string ShoppingCenterName {get; set;}
        // [JsonIgnore]
        public string Location {get; set;}
        // [JsonIgnore]
        public string StoreName {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HouseholdWasteOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HouseholdWasteRevenue {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HazardousWasteOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HazardousWasteRevenue {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RecyclableWasteOutput {get; set;}
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RecyclableWasteRevenue {get; set;}
        



        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}