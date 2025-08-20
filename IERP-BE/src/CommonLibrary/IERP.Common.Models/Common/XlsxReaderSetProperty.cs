using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Core.Entities.Common
{
    [Table("XlsxReaderSetProperties", Schema = "cmn")]
    public class XlsxReaderSetProperty : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string DTWhereClause { get; set; }

        public string FromProperyName { get; set; }

        public string ToProperyName { get; set; }

        public int ValidationDTIndex { get; set; }

        public Guid XlsxReaderConfigId { get; set; }

        [ForeignKey(nameof(XlsxReaderConfigId))]
        public virtual XlsxReaderConfig XlsxReaderConfig { get; set; }
    }
}
