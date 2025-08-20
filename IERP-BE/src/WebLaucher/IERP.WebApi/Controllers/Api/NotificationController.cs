using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Application.Services.Hubs;
using IERP.Common.Runtime.Session;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/notification")]
    [ApiController]
    public class NotificationController : BaseApiController
    {
        private readonly IHubContext<NotificationHub> _notificationHubContext;

        private readonly IConnectionManager _userConnectionManager;

        private readonly INotificationService _notificationService;

        private readonly IApiSession _apiSession;

        public NotificationController(
            IHubContext<NotificationHub> notificationHubContext,
            IApiSession apiSession,
            IConnectionManager userConnectionManager,
            INotificationService notificationService)
        {
            _notificationHubContext = notificationHubContext;
            _userConnectionManager = userConnectionManager;
            _notificationService = notificationService;
            _apiSession = apiSession;
        }

        /// <summary>
        /// Lấy danh sách thông báo
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<NotificationDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] bool? isRead)
        {
            var response = new BaseResponse<IPagedResult<NotificationDto>>
            {
                Data = await _notificationService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new NotificationFilterDto()
                    {
                        UserId = _apiSession.UserId.Value,
                        IsRead = isRead
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đánh dấu là đã đọc
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("make-as-read")]
        public async Task<BaseResponse<bool>> MakeAsReadAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _notificationService.MakeAsReadAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đánh dấu là đã đọc tất cả
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("read-all")]
        public async Task<BaseResponse<bool>> MakeAsReadAllAsync()
        {
            var response = new BaseResponse<bool>
            {
                Data = await _notificationService.MakeAsReadAllAsync(),
                IsSuccess = true
            };
            return response;
        }
    }
}
