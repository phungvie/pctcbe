using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("TK2Details", Schema = "main")]
    public class TK2Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string ContractNo { get; set; }
        public string ShoppingCenterNo { get; set; }
        // [JsonIgnore]
        public string? ShoppingCenterName { get; set; }
        // [JsonIgnore]
        public string Location { get; set; }
        // [JsonIgnore]
        public string? Store { get; set; }
        // [JsonIgnore]
        public string? StoreChain { get; set; }
        // [JsonIgnore]
        public double? AcreageOfRentroll { get; set; }
        // [JsonIgnore]
        public string? MonthOfTarget { get; set; }

        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? CompletionDateSAP { get; set; }
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? StartPlanDate { get; set; }
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? EndPlanDate { get; set; }


        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RentalPriceSAP { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ServiceFeeSAP { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? LeasedAcreageTarget { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RentalPriceTarget { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RentalPriceOfPlan { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ServiceFeeTarget { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCenterId { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
