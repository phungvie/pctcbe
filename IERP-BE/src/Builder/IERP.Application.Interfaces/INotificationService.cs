using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;

namespace IERP.Application.Interfaces
{
    public interface INotificationService
    {
        Task<IPagedResult<NotificationDto>> FilterAsync(PagingDto paging, NotificationFilterDto filterDto);

        Task<bool> MakeAsReadAsync(EntityDto dto);

        Task<bool> MakeAsReadAllAsync();

        Task PushTemplateNotificationAsync(NotificationCreateDto dto);

        Task PushTemplateNotificationAsync(FootfallNotificationCreateDto dto);

        Task PushDisableUserNotificationHubAsync(Guid userId);

        Task PushPasswordChangeNotificationHubAsync(Guid userId);
    }
}
