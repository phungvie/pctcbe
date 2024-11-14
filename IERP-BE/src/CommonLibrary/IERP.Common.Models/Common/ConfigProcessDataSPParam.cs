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
    [Table("ConfigProcessDataSPParams", Schema = "cmn")]
    public class ConfigProcessDataSPParam : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        [StringLength(100)]
        public string? ParamName { get; set; }

        [StringLength(50)]
        public string? DataType { get; set; }

        public bool IsRequired { get; set; } = false;

        [StringLength(255)]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint")]
        public int? SortOrder { get; set; }

        public Guid? ConfigProcessDataId { get; set; }

        [ForeignKey(nameof(ConfigProcessDataId))]
        public virtual ConfigProcessData ConfigProcessData { get; set; }
    }
}
