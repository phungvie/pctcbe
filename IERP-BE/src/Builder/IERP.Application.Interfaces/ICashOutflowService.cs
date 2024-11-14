using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;

namespace IERP.Application.Interfaces
{
    public interface ICashOutflowService
    {
        Task<IPagedResult<CashOutflowResultDto>> FilterAsync(PagingDto pagingDto, CashOutflowFilterDto filterDto);

        Task<CashOutflowDto> GetAsync(TemplateUploadReqDto dto);

        Task<bool> ImportDataAsync(UploadCashOutflowRequest uploadReportRequest);

        Task<bool> ConfirmTemplateAsync(TemplateUploadReqDto dto);

        Task<bool> CancelTemplateAsync(TemplateUploadReqDto dto);

        Task<bool> ApproveTemplateAsync(TemplateUploadReqDto dto);

        Task<bool> RefuseTemplateAsync(TemplateUploadReqDto dto);

        Task<FileDescription> ExportDataAsync(TemplateUploadReqDto dto);

        Task<FileDescription> DownloadTemplateAsync(string type, Dictionary<string, string> dicFilterParams);
    }
}
