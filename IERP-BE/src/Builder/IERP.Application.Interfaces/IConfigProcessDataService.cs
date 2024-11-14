using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Common.Models.Common;

namespace IERP.Application.Interfaces
{
    public interface IConfigProcessDataService
    {
        Task<IPagedResult<ConfigProcessDataResultDto>> FilterAsync(PagingDto pagingDto, ConfigProcessDataFilterDto filterDto);

        Task<bool> CreateAsync(ConfigProcessDataCreateDto dto);

        Task<ConfigProcessDataDto> GetAsync(Guid id);

        Task<bool> UpdateAsync(ConfigProcessDataUpdateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);

        Task<SPParamExecuteResDto> ExecuteAsync(Guid configProcessDataId, ConfigProcessDataSPParamExecuteDto[] dtos);

        Task<ProcessActionResultDto[]> GetListActionAsync();

        Task<IPagedResult<ExecuteSPHistoryDto>> GetHistoryAsync(PagingDto pagingDto, ExecuteSPHistoryFilterDto filterDto);
    }
}
