using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IRoleRoleOption
    {
        Task<bool> CreateAsync(MdTitleCreateDto dto);
        Task<bool> DeleteAsync(EntityDto dto);
        Task<IPagedResult<MdTitleDto>> FilterAsync(PagingDto paging, MdTitleFilterDto filterDto);
        Task<MdTitleDto> GetAsync(Guid id);
        Task<bool> UpdateAsync(MdTitleUpdateDto dto);
    }
}
