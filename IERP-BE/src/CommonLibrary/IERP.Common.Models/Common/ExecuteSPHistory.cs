using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Common
{
    [Table("ExecuteSPHistories", Schema = "cmn")]
    public class ExecuteSPHistory : IEntityBase<Guid>, ISoftDeletableEntity, ICreatedAuditableEntity
    {
        [Key]
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }

        [Column("ExecutedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("ExecutedBy")]
        public Guid? CreatedBy { get; set; }

        public string? StoredProcedureName { get; set; }

        public string? ExecuteParams { get; set; }

        public bool? IsSuccess { get; set; }

        public string? ErrorMsg { get; set; }

        [Column(TypeName = "BigInt")]
        public long? ElapsedMilliseconds { get; set; }

        public Guid? ConfigProcessDataId { get; set; }
    }
}
