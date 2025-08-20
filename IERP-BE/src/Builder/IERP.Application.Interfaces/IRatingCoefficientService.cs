using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IRatingCoefficientService
    {
        Task<IPagedResult<RatingCoefficientDto>> FilterAsync(PagingDto pagingDto);

        Task<RatingCoefficientDto> GetAsync(Guid id);

        Task<bool> CreateAsync(RatingCoefficientCreateDto dto);

        Task<bool> UpdateAsync(RatingCoefficientUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);
    }
}
