using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.External;

namespace IERP.Application.Interfaces
{
    public interface IPeriodDataSourceConfigService
    {
        Task<VReportVersionDto[]> GetReportVersionAsync(Guid reportPeriodId);

        Task<bool> SavePeriodDataSourceAsync(Guid reportPeriodId, PeriodDataSoureConfigDto[] dtos);

        Task<PeriodDataSoureConfigDto[]> GetPeriodDataSourceAsync(Guid reportPeriodId);
    }
}
