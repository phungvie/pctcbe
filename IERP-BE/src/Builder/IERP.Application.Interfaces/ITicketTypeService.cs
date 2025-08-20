using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface ITicketTypeService
    {
        Task<IPagedResult<TicketTypeDto>> FilterAsync(PagingDto pagingDto);

        Task<TicketTypeDto> GetAsync(Guid id);

        Task<bool> CreateAsync(TicketCreateDto dto);

        Task<bool> UpdateAsync(TicketUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);
    }
}
