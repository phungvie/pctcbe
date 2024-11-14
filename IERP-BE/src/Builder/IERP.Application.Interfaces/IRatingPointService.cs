using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IRatingPointService
    {
        Task<IPagedResult<RatingPointDto>> FilterAsync(PagingDto pagingDto, RatingPointFilterDto userFilterDto);

        Task<RatingPointDto> GetAsync(Guid id);

        Task<bool> CreateAsync(RatingPointCreateDto dto);

        Task<bool> UpdateAsync(RatingPointUpdateDto dto);

        Task<bool> CompleteAsync(EntityDto dto);

        Task<bool> ChangeActivityAsync(EntityDto dto);

        Task<bool> DeleteAsync(EntityDto dto);
    }
}
