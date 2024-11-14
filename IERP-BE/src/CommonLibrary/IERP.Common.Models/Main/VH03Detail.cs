using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("VH03Details", Schema = "main")]
    public class VH03Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter))]
        public int? RowIndex { get; set; }

        public string? No { get; set; }

        public string? Name { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month01 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month02 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month03 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month04 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month05 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month06 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month07 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month08 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month09 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month10 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month11 { get; set; }

        [NetJson.JsonConverter(typeof(IntergerJsonConverter), 0)]
        public int? Month12 { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
