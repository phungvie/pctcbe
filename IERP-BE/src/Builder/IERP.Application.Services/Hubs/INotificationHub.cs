using IERP.Application.Dtos.Common;

namespace IERP.Application.Services.Hubs
{
    public interface INotificationHub
    {
        public Task SendMessage(NotificationDto notificationDto);

        public Task SendDisableUser();

        public Task SendDisabledToken();
    }
}
