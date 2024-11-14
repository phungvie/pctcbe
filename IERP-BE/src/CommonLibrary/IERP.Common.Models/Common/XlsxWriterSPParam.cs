using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("XlsxWriterSPParams", Schema = "cmn")]
    public class XlsxWriterSPParam : IEntityBase<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(50)]
        public string? ParamName { get; set; }

        [StringLength(255)]
        public string? ParamValue { get; set; }

        [StringLength(50)]
        public string? DataType { get; set; }

        public bool? IsFromInput { get; set; }

        [StringLength(100)]
        public string? PropertyName { get; set; }

        public byte? SortOrder { get; set; }

        public Guid? XlsxWriterConfigId { get; set; }

        [ForeignKey(nameof(XlsxWriterConfigId))]
        public virtual XlsxWriterConfig XlsxWriterConfig { get; set; }
    }
}
