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
    [Table("TypeOfActivityDetails", Schema = "cmn")]
    public class TypeOfActivityDetail : IEntityBase<Guid>, ISoftDeletableEntity
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public string ActionName { get; set; }

        public int? SortOrder { get; set; }
    }
}
