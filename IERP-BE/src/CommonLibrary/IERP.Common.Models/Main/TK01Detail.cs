using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("TK1Details", Schema = "main")]
    public class TK1Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string ShoppingCenterNo { get; set; }
        // [JsonIgnore]
        public string? ShoppingCenterName { get; set; }
        // [JsonIgnore]
        public string LocationTK1 { get; set; }
        // [JsonIgnore]
        public string? Store { get; set; }
        // [JsonIgnore]
        public string? StoreChain { get; set; }
        // [JsonIgnore]
        public double? AcreageOfRentroll { get; set; }
        
        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? CompletionDate { get; set; }
        public string? ContractNoTK1 { get; set; }

        public string? ContractStatus { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? LeasedAcreage { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RentalPrice { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ServiceFee { get; set; }

        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? LeaseStartDate { get; set; }

        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? LeaseEndDate { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCenterId { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
