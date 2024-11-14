using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{

    [Table("XlsxWriterConfigs", Schema = "cmn")]
    public class XlsxWriterConfig : IEntityBase<Guid>, ISoftDeletableEntity
    {

        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string Type { get; set; }

        public string FileName { get; set; }

        public string SheetName { get; set; }

        public int SheetIndex { get; set; } = 0;

        public bool HasDefineNames { get; set; } = false;

        public bool HasUseColumnCaption { get; set; } = true;

        public bool HasUseComment { get; set; } = false;

        public bool HasDataInitialization { get; set; } = false;

        public string StoredProcedureName { get; set; }

        public virtual IEnumerable<XlsxWriterColumn> XlsxWriterColumns { get; set; }

        public virtual IEnumerable<XlsxWriterSPParam> XlsxWriterSPParams { get; set; }
    }
}
