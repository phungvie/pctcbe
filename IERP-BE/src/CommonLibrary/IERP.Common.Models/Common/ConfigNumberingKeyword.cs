using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("ConfigNumberingKeywords", Schema = "cmn")]
    public class ConfigNumberingKeyword : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string ConfigValue { get; set; }

        public string ConfigText { get; set; }

        public string ConfigGroup { get; set; }

        public int SortOrder { get; set; }
    }
}
