using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface IQuestionService
    {
        Task<IPagedResult<QuestionDto>> FilterAsync(PagingDto paging, QuestionFilterDto filterDto);

        Task<QuestionDto> GetAsync(Guid id);

        Task<bool> UpdateAsync(QuestionUpdateDto dto);

        Task<bool> ChangeActivityAsync(EntityDto dto);

        Task<bool> ChangeSortOrderAsync(QuestionUpdateOrderDto dto);

        Task<bool> SwapOrderAsync(QuestionSwapOrderDto dto);

        Task<bool> ImportAsync(UploadFileDto fileDto);

        Task<FileDescription> DownloadTemplateAsync();
    }
}
