using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IDivisionService
    {
        Task<IPagedResult<DivisionDto>> FilterAsync(PagingDto pagingDto, DivisionFilterDto filterdto);

        Task<DivisionDto> GetAsync(Guid id);

        Task<bool> CreateAsync(DivisionCreateDto dto);

        Task<bool> UpdateAsync(DivisionUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);

        Task<bool> DeleteAllAsync();
    }
}
