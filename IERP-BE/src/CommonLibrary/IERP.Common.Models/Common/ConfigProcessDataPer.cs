using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;
using IERP.Common.Models.Identity;
using IERP.Core.Entities.Common;

namespace IERP.Common.Models.Common
{
    [Table("ConfigProcessDataPers", Schema = "cmn")]
    public class ConfigProcessDataPer : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public Guid UserGroupId { get; set; }

        public Guid ConfigProcessDataId { get; set; }

        [ForeignKey(nameof(ConfigProcessDataId))]
        public virtual ConfigProcessData ConfigProcessData { get; set; }

        [ForeignKey(nameof(UserGroupId))]
        public virtual ShortAppUserGroup UserGroup { get; set; }
    }
}
