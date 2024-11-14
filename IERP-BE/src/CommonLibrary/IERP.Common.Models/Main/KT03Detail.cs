using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;

namespace IERP.Core.Entities.Main
{
    [Table("KT03Details", Schema = "main")]
    public class KT03Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        [JsonIgnore]
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public DateTime? CreatedAt { get; set; }

        [JsonIgnore]
        public Guid? CreatedBy { get; set; }

        public string? Name { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BeginInventorySigned { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BeginInventoryDeposit { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BeginInventoryNoDeposit { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BeginInventoryYearExpectedRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OpenSaleYear { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ApartmentCustomerHandOverQty { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RevenueCustomerHandOver { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ApartmentSignedSaleContactYearQty { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? SaleContactYearAmount { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ApartmentSaleMonthQty { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RevenueMonthAmount { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CostMonthAmount { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ApartmentSoldeNotYetHandOverQty { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RevenueSoldNotYetHandOverAmount { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RemainingFundDeposit { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RemainingFundNoDeposit { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RemainingApartmentFundRevenueAmount { get; set; }

        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}
