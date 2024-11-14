using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IFinancialPlanService
    {
        Task<FileDescription> ExportDataAsync(DateTime reportDate, int beginYear);

        Task<IPagedResult<FinancialPlanExportHistoryDto>> FilterAsync(PagingDto pagingDto, FinancialPlanExportHistoryFilterDto filterDto);

        Task<bool> RefuseAsync(EntityDto entityDto);

        Task<bool> ApproveAsync(EntityDto entityDto);

        Task<bool> CancelAsync(EntityDto entityDto);

        Task<bool> ConfirmAsync(EntityDto entityDto);

        Task<FileDescription> DownloadAsync(EntityDto entityDto);

        Task PushChangeDWHStatus(Guid historyId, string status);
    }
}
