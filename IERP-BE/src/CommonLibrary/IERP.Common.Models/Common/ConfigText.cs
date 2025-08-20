using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{

    [Table("ConfigTexts", Schema = "cmn")]
    public class ConfigText : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string ConfigGroup { get; set; }

        public string ConfigKey { get; set; }

        public string ConfigValue { get; set; }

        public string DisplayText { get; set; }

        public byte? ConfigOrder { get; set; }
    }
}
