using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IIndustryQuitRatioService
    {
        Task<IPagedResult<IndustryQuitRatioDto>> FilterAsync(PagingDto paging, IndustryQuitRatioFilterDto filterDto);

        Task<IndustryQuitRatioDto> GetAsync(Guid id);

        Task<bool> UpdateAsync(IndustryQuitRatioUpdateDto dto);

        Task<bool> GenerationAsync(int year);
    }
}
