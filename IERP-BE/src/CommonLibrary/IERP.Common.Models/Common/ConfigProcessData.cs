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
    [Table("ConfigProcessDatas", Schema = "cmn")]
    public class ConfigProcessData : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string? ActionName { get; set; }

        public string? ButtonName { get; set; }

        public string? StoredProcedureName { get; set; }

        public ICollection<ConfigProcessDataPer> ConfigProcessDataPers { get; set; }

        public ICollection<ConfigProcessDataSPParam> ConfigProcessDataSPParams { get; set; }
    }
}
