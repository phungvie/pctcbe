using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions.JsonConverters;
using NetJson = Newtonsoft.Json;
namespace IERP.Core.Entities.Main
{
    [Table("CM01Details", Schema = "main")]
    public class CM01Detail : IEntityBase<Guid>, ICreatedAuditableEntity, ISoftDeletableEntity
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
        public string Month { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ElectricityOutput { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? ElectricityPrice { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? WaterOutput { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? WaterPrice { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? COPChilerOutput { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? COPChilerPrice { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? GasOutput { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? GasPrice { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OtherEnergyOutput { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? OtherEnergyPrice { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HouseholdWastePublic { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HazardousWastePublic { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RecyclableWastePublic { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HouseholdWasteStore { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? HazardousWasteStore { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RecyclableWasteStore { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? MouseTrapNumber { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TGXSubscriptionRevenue { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TGXFrequentRevenue { get; set; }

        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfCharteredCar { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfCharteredMotor { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfCharteredBike { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfFrequentCar { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfFrequentMotor { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? TurnOfFrequentBike { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? NumberOfCarSlotAsPlan { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? NumberOfMotorSlotAsPlan { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? NumberOfBikeSlotAsPlan { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarMagneticCard { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? MotorMagneticCard { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BikeMagneticCard { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CarTicket { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? MotorTicket { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? BikeTicket { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? CoefficientOfPlan { get; set; }
        [NetJson.JsonConverter(typeof(DoubleJsonConverter), 0.0)]
        public double? RevenueOfLeaseForTrashBasket { get; set; }



        [JsonIgnore]
        public Guid TemplateUploadId { get; set; }

        [JsonIgnore]
        public Guid? ShoppingCentreId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(TemplateUploadId))]
        public virtual TemplateUpload TemplateUpload { get; set; }
    }
}