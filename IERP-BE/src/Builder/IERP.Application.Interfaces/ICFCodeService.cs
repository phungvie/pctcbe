using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Common.Models.Common;

namespace IERP.Application.Interfaces
{
    public interface ICFCodeService
    {
        Task<IPagedResult<CFCodeDto>> FilterAsync(PagingDto pagingDto, CFCodeFilterDto filterDto);

        Task<CFCodeDto> GetAsync(EntityTypeDto dto);

        Task<bool> ImportAsync(string type, UploadFileDto dto);

        Task<bool> CreateAsync(CFCodeCreateDto dto);

        Task<bool> UpdateAsync(CFCodeUpdateDto dto);

        Task<bool> DeleteAsync(EntityTypeDto dto);

        Task<bool> DeleteAllAsync(string type);

        Task<FileDescription> DownloadTemplateAsync();
    }
}
