using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.External
{
    [Keyless]
    public class VCompany : IEntityBase
    {
        [Column("CODE")]
        public string CompanyNo { get; set; }
    }
}
