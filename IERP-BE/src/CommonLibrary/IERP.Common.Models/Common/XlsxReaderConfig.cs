using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("XlsxReaderConfigs", Schema = "cmn")]
    public class XlsxReaderConfig : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string SheetType { get; set; }

        public int DataSheetIndex { get; set; } = 0;

        public int BeginDataRow { get; set; } = 1;

        public bool HasComputedData { get; set; }

        public bool HasDetectType { get; set; }

        public bool HasContainsHeader { get; set; }

        public bool HasCheckDataIsValid { get; set; }

        public bool HasSetPropertyValue { get; set; }

        public string StoredProcedureName { get; set; }

        public bool HasReplateValueConfig { get; set; }

        public virtual IEnumerable<XlsxReaderColumn> XlsxReaderColumns { get; set; }

        public virtual IEnumerable<XlsxReaderSetProperty> XlsxReaderSetProperties { get; set; }
    }
}
