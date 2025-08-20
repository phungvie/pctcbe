
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces.Internal
{
	public interface ISystemService
	{
		Task<IPagedResult<SystemDto>> FilterAsync(PagingDto pagingDto);
		Task<SystemDto> GetAsync(Guid id);
		Task<bool> CreateAsync(SystemCreateDto dto);
		Task<bool> UpdateAsync(SystemUpdateDto dto);
		Task<bool> DeleteAsync(EntityDto dto);
		Task<bool> DeleteAllAsync();
	}
}
