using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Dtos.Main.Inputs
{
    public class ReportCompanyUpdateDto
    {
        public Guid Id { get; set; }

        public string CompanyNo { get; set; }

        public string? FromPeriod { get; set; }

        public string? ToPeriod { get; set; }
    }
}
