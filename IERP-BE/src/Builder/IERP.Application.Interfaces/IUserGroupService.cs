using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IUserGroupService
    {
        Task<IPagedResult<UserGroupResultDto>> FilterAsync(PagingDto pagingDto, FilterDto baseFilterDto);

        Task<UserGroupDto> GetAsync(Guid id);

        Task<bool> CreateAsync(UserGroupCreateDto dto);

        Task<bool> UpdateAsync(UserGroupUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);

        Task<IEnumerable<ModuleDto>> GetFeatureById(Guid id);
    }
}
