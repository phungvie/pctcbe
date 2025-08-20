using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{

    [Table("XlsxReaderColumns", Schema = "cmn")]
    public class XlsxReaderColumn : IEntityBase<Guid>, ISoftDeletableEntity, ICloneable
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public int ColumnIndex { get; set; }

        public string ColumnName { get; set; }

        public string MapToProperyName { get; set; }

        public string DataType { get; set; }

        public int ColumnWidth { get; set; }

        public bool HasCheckDataIsValid { get; set; }

        public string ValidateExpression { get; set; }

        public string ValidateErrorMessage { get; set; }

        public bool HasReplateValueConfig { get; set; }

        public string? ConfigTextGroup { get; set; }

        public bool IsUniqueColumn { get; set; }

        public bool IsRenderColumn { get; set; }

        public string? RenderColumnFormatStr { get; set; }

        public int ValidationDTIndex { get; set; }

        public Guid XlsxReaderConfigId { get; set; }

        [ForeignKey(nameof(XlsxReaderConfigId))]
        public virtual XlsxReaderConfig XlsxReaderConfig { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
