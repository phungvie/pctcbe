using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Common.Models.Common;

namespace IERP.Application.Interfaces
{
    public interface IDepartmentService
    {
        Task<IPagedResult<DepartmentDto>> FilterAsync(PagingDto pagingDto, DepartmentFilterDto filterdto);

        Task<DepartmentDto> GetAsync(Guid id);

        Task<bool> CreateAsync(DepartmentCreateDto dto);

        Task<bool> UpdateAsync(DepartmentUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);

        Task<bool> DeleteAllAsync();
    }
}
