using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.Main
{

    [Table("ReportCompanies", Schema = "main")]
    public class ReportCompany : IFullEntity<Guid>
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public Guid? ModifiedBy { get; set; }

        public string CompanyNo { get; set; }

        [Column(TypeName = "date")]
        public DateTime? FromPeriod { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ToPeriod { get; set; }
    }
}
