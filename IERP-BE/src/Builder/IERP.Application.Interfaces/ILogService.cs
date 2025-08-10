
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
	public interface ILogService
	{
		Task<IPagedResult<LogDto>> FilterAsync(PagingDto pagingDto);
		Task<LogDto> GetAsync(Guid id);
		//Task<bool> CreateAsync(SystemCreateDto dto);
		//Task<bool> UpdateAsync(SystemUpdateDto dto);
		Task<bool> DeleteAsync(EntityDto dto);
		Task<bool> DeleteAllAsync();
	}
}
