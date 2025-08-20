using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IShoppingCentreService
    {
        Task<IPagedResult<ShoppingCentreDto>> FilterAsync(PagingDto paging, ShoppingCentreFilterDto filterDto);

        Task<IPagedResult<ShoppingCentreDto>> FilterWithDataPermissionAsync(PagingDto paging, ShoppingCentreFilterDto filterDto);

        Task<ShoppingCentreDto> GetAsync(Guid id);

        Task<bool> UpdateAsync(ShoppingCentreUpdateDto dto);
    }
}
