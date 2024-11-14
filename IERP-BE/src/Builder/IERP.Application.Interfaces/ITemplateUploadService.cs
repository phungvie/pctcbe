using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface ITemplateUploadService
    {
        Task<IPagedResult<TemplateUploadResultDto>> FilterAsync(PagingDto pagingDto, TemplateUploadFilterDto filterDto);
        Task<TemplateUploadResultDto[]> FilterAsync(TemplateUploadFilterDto filterDto);

        Task<TemplateUploadDto> GetAsync(TemplateUploadReqDto dto);

        Task<bool> ImportDataAsync(UploadReportRequest uploadReportRequest);

        Task<bool> ConfirmTemplateAsync(TemplateUploadReqDto dto);

        Task<bool> CancelTemplateAsync(TemplateUploadReqDto dto);

        Task<bool> ApproveTemplateAsync(TemplateUploadReqDto dto);
        Task<bool> ApproveMultiTemplateAsync(string templateType, List<Guid> dtos, bool isAllTemplate = false);

        Task<bool> RefuseTemplateAsync(TemplateUploadReqDto dto);
        Task<bool> RefuseMultiTemplateAsync(string templateType, List<Guid> dtos, bool isAllTemplate = false);

        Task<FileDescription> ExportDataAsync(TemplateUploadReqDto dto);

        Task<FileDescription> DownloadTemplateAsync(string type, Dictionary<string, string> dicFilterParams);
    }
}
