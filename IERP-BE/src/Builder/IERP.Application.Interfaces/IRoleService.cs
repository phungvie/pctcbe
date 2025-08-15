using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IRoleService
    {
        Task<bool> CreateAsync(RoleCreateDto dto);
        Task<bool> DeleteAsync(EntityDto dto);
        Task<IPagedResult<RoleDto>> FilterAsync(PagingDto paging, RoleFilterDto filterDto);
        Task<RoleDto> GetAsync(Guid id);
        Task<bool> UpdateAsync(RoleUpdateDto dto);
    }
}
