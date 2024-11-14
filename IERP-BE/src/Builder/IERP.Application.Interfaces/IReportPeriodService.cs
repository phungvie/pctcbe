using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IReportPeriodService
    {
        Task<IPagedResult<ReportPeriodDto>> FilterAsync(PagingDto pagingDto, ReportPeriodFilterDto userFilterDto);

        Task<bool> ChangeActivityAsync(EntityDto dto);
        
        Task<bool> ChangeKHTCActivityAsync(EntityDto dto);

        Task<bool> ChangeBPCVersionAsync(ReportPeriodBPCVersionUpdateDto dto);
        Task<bool> ChangeBCQTVHActivityAsync(EntityDto dto);
        Task<bool> ChangeUKQKDActivityAsync(EntityDto dto);
    }
}
