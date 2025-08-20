using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using IERP.Core.Entities.Common;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("VH02FootfallDetails", Schema = "main")]
    public class VH02FootfallDetail : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        [JsonIgnore]
        public DateTime? ModifiedAt { get; set; }

        [JsonIgnore]
        public Guid? ModifiedBy { get; set; }

        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime Date { get; set; }

        [JsonIgnore]
        public Guid ShoppingCentreId { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int TotalCustomerQty { get; set; }

        
        public string Status { get; set; }

        [ForeignKey(nameof(ShoppingCentreId))]
        public ShoppingCentre ShoppingCentre { get; set; }

    }
}
