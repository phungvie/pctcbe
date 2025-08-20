using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IFootfallService
    {
        Task<IPagedResult<VH02FootfallDetailDto>> FilterAsync(PagingDto pagingDto, VH02FootfallFilterDto vH02FootfallFilterDto);
        Task<IPagedResult<VH02FootfallDetailOverviewDto>> FilterOverviewAsync(PagingDto pagingDto, VH02FootfallOverviewFilterDto vH02FootfallFilterDto);
        Task<VH02FootfallDetailDto> GetAsync(Guid id);
        Task<bool> CreateAsync(VH02FootfallDetailCreateDto dto);
        Task<bool> UpdateAsync(VH02FootfallDetailUpdateDto dto);
        Task<bool> CompleteAsync(Guid[] dtos);
        Task<bool> RejectAsync(Guid[] dtos);
    }
}
