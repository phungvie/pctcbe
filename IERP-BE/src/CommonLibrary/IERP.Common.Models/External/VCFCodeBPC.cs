using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using IERP.Common.EntityInterface;

namespace IERP.Common.Models.External
{
    [Keyless]
    public class VCFCodeBPC : IEntityBase
    {
        [Column(name: "REPORT_DATE", TypeName = "date")]
        public DateTime ReportDate { get; set; }

        [Column("PROFIT_CENTER_CODE")]
        public string? ShoppingCentreNo { get; set; }

        [Column("PROFIT_CENTER_NAME")]
        public string? ShoppingCentreName { get; set; }

        [Column("YEAR")]
        public int Year { get; set; }

        [Column("MONTH", TypeName = "tinyint")]
        public int Month { get; set; }

        [Column("BPC_ACCOUNT_CODE")]
        public string? BPCAccountCode { get; set; }

        [Column("BPC_ACCOUNT_NAME")]
        public string? BPCAccountName { get; set; }

        [Column("CF_CODE")]
        public string? CFCodeNo { get; set; }

        [Column("CF_NAME")]
        public string? CFCodeName { get; set; }

        [Column("AMOUNT", TypeName = "decimal(29, 9)")]
        public decimal? Amount { get; set; }
    }
}
