using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("VH02Details", Schema = "main")]
    public class VH02Detail : IFullEntity<Guid>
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

        [NetJson.JsonConverter(typeof(IntergerJsonConverter))]
        public int? RowIndex { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        [NetJson.JsonConverter(typeof(DateJsonConverter))]
        [JsonConverter(typeof(DateFormatJsonConverter))]
        public DateTime? Date { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? TotalCustomerQty { get; set; }

       

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
