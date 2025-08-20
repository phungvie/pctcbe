using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface ISurveyResultService
    {
        Task<IPagedResult<TemplateUploadResultDto>> FilterAsync(PagingDto pagingDto, TemplateUploadFilterDto filterDto);

        Task<TemplateUploadDto> GetAsync(Guid id);

        Task<IPagedResult<DCDV03DetailDto>> GetDetailAsync(PagingDto pagingDto, Guid id);

        Task<bool> ImportDataAsync(UploadReportRequest uploadReportRequest);

        Task<bool> ConfirmTemplateAsync(EntityDto dto);

        Task<bool> CancelTemplateAsync(EntityDto dto);

        Task<bool> ApproveTemplateAsync(EntityDto dto);

        Task<bool> RefuseTemplateAsync(EntityDto dto);

        Task<FileDescription> ExportDataAsync(EntityDto dto);

        Task<FileDescription> DownloadTemplateAsync();
    }
}
