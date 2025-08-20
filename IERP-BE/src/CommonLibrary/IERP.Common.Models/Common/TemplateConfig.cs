using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Common
{
    [Table("TemplateConfigs", Schema = "cmn")]
    public class TemplateConfig : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string Type { get; set; }

        public bool IsRequiredPeriod { get; set; } = false;

        public bool? IsRequiredPeriodWhenExport { get; set; } = false;

        public string PeriodType { get; set; }

        public bool HasPivotData { get; set; } = false;

        public string? DynamicType { get; set; }

        public int? FromValue { get; set; }

        public int? ToValue { get; set; }

        public string? PropStatusCheck { get; set; }
    }
}
