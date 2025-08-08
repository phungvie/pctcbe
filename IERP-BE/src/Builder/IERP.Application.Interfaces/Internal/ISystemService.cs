
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces.Internal
{
	public interface ISystemService
	{
		Task<SystemDto> GetAsync(Guid id);
		Task<bool> CreateAsync(SystemCreateDto dto);
	}
}
