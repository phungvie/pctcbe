using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<IPagedResult<CompanyDto>> FilterAsync(PagingDto pagingDto, CompanyFilterDto filterdto);

        Task<CompanyDto> GetAsync(Guid id);

        Task<bool> ImportAsync(UploadFileDto uploadFileDto);

        Task<bool> UpdateAsync(CompanyUpdateDto dto);

        Task<bool> CreateAsync(CompanyCreateDto dto);

        Task<FileDescription> DownloadTemplateAsync();

        Task<bool> DeleteAsync(EntityDto dto);

        Task<bool> DeleteAllAsync();
    }
}
