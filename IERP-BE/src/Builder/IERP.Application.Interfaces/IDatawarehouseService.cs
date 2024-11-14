using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IDataWarehouseService
    {
        Task<DataWarehouseDto> GetAsync();

        Task<bool> UpdateAsync(DataWarehouseUpdateDto dto);
    }
}
