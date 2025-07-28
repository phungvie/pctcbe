using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("XlsxWriterColumns", Schema = "cmn")]
    public class XlsxWriterColumn : IEntityBase<Guid>, ISoftDeletableEntity, ICloneable
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public int ColumnIndex { get; set; }

        public string ColumnName { get; set; }

        public string ColumnCaption { get; set; }

        public double? ColumnWidth { get; set; }

        public string? ColumnExpression { get; set; }

        public string? ColumnDataType { get; set; }

        public string? NumberFormat { get; set; }

        public string? Description { get; set; }

        public bool? IsEditExpression { get; set; }

        public bool? IsAutoSizeColumn { get; set; }

        public bool? IsHeaderWrapText { get; set; } = false;

        public bool? IsWrapText { get; set; } = false;

        public string? HorizontalAlignment { get; set; }

        public bool? HasDataInitialization { get; set; } = false;

        public bool? IsRowIndex { get; set; }

        public string DataPropertyName { get; set; }
        public string IsFormula {get; set;}

        public bool? IsDataConfigText { get; set; }

        public string ConfigTextGroup { get; set; }

        public bool? IsDataList { get; set; }

        public string DataListConfigTextGroup { get; set; }

        public bool IsRenderColumn { get; set; }

        public string RenderColumnFormatStr { get; set; }
        public int? DataListIndex { get; set; }
        public bool? IsStyleRequired { get; set; }
        public Guid XlsxWriterConfigId { get; set; }

        [NotMapped]
        public string? DataListFromFomular { get; set; }

        [NotMapped]
        public string ColumnCaptionColor { get; set; }

        [ForeignKey(nameof(XlsxWriterConfigId))]
        public virtual XlsxWriterConfig XlsxWriterConfig { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
