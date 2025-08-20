using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface INpsCriteriaService
    {
        Task<IPagedResult<NpsCriteriaDto>> FilterAsync(PagingDto pagingDto, NpsCriteriaFilterDto userFilterDto);

        Task<NpsCriteriaDto> GetAsync(Guid id);

        Task<bool> CreateAsync(NpsCriteriaCreateDto dto);

        Task<bool> UpdateAsync(NpsCriteriaUpdateDto dto);

        Task<bool> CompleteAsync(EntityDto dto);

        Task<bool> ChangeActivityAsync(EntityDto dto);

        Task<bool> DeleteAsync(EntityDto dto);
    }
}
