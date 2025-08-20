using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("TTKD2Details", Schema = "main")]
    public class TTKD2Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string? ContractNo { get; set; }
        // [JsonIgnore]
        public string Location { get; set; }
        // [JsonIgnore]
        public string? Store { get; set; }
        // [JsonIgnore]
        public string? Status { get; set; }
        public string? Business { get; set; }
        public string? Rating { get; set; }
        public string? Note { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCenterId { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
