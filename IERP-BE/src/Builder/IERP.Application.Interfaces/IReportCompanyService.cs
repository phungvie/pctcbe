using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.External;

namespace IERP.Application.Interfaces
{
    public interface IReportCompanyService
    {
        Task<IPagedResult<ReportCompanyDto>> FilterAsync(PagingDto pagingDto, ReportCompanyFilterDto filterdto);

        Task<ReportCompanyDto> GetAsync(Guid id);

        Task<bool> UpdateAsync(ReportCompanyUpdateDto dto);

        Task<bool> CreateAsync(ReportCompanyCreateDto dto);

        Task<bool> DeleteAsync(EntityDto dto);
    }
}
