using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
	[Table("CN02Details", Schema = "main")]
	public class CN02Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
		public string ShoppingCenterName { get; set; }
		public string? StaffManager { get; set; }
		// [JsonIgnore]
		public string? ChainNo { get; set; }
		// [JsonIgnore]
		public string? CustomerNo { get; set; }
		// [JsonIgnore]
		public string? CustomerName { get; set; }
		// [JsonIgnore]
		public string? ContractNo { get; set; }
		// [JsonIgnore]
		public string Location { get; set; }
		// [JsonIgnore]
		public string? StoreName { get; set; }
		// [JsonIgnore]
		public string? ContractStatus { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? OldTargetDebt { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? NewTargetDebt { get; set; }
		// [JsonIgnore]
		public string? ContractType { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D01 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D02 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D03 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D04 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D05 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D06 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D07 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D08 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D09 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D10 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D11 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D12 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D13 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D14 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D15 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D16 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D17 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D18 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D19 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D20 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D21 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D22 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D23 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D24 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D25 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D26 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D27 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D28 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D29 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D30 { get; set; }
		[NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
		public double? D31 { get; set; }
		// [JsonIgnore]

		[JsonIgnore]
		public Guid TemplateUploadId { get; set; }

		[JsonIgnore]
		public Guid? ShoppingCentreId { get; set; }

		[JsonIgnore]
		[ForeignKey(nameof(TemplateUploadId))]
		public virtual TemplateUpload TemplateUpload { get; set; }
	}
}