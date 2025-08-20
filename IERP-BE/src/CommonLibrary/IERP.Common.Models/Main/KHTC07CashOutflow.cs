using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Main
{
    [Table("KHTC07CashOutflows", Schema = "main")]
    public class KHTC07CashOutflow : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string ShoppingCentreNo { get; set; }

        public string ShoppingCentreName { get; set; }

        public string BPCNo { get; set; }

        public string BPCName { get; set; }

        public string CFCodeNo { get; set; }

        public string CFCodeName { get; set; }

        public double? Amount { get; set; }

        public Guid? CFCodeId { get; set; }

        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        public Guid? TemplateUploadId { get; set; }
    }
}
