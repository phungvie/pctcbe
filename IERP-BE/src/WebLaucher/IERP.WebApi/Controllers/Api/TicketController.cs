using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.Enums;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/ticket")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TicketController : BaseApiController
    {
        private readonly ITicketTypeService _ticketTypeService;

        public TicketController(ITicketTypeService ticketTypeService)
        {
            _ticketTypeService = ticketTypeService;
        }

        /// <summary>
        /// Lấy danh sách loại vé
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.TicketManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<TicketTypeDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize)
        {
            var response = new BaseResponse<IPagedResult<TicketTypeDto>>
            {
                Data = await _ticketTypeService.FilterAsync(
                    new PagingDto(page, pageSize)),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin loại vé
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.TicketManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<TicketTypeDto>> GetAsync(Guid id)
        {
            var data = await _ticketTypeService.GetAsync(id);
            var response = new BaseResponse<TicketTypeDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới loại vé
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.TicketManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(TicketCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ticketTypeService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật loại vé
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.TicketManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(TicketUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ticketTypeService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xoá loại vé
        /// </summary>
        [FeatureAuthorize(FeatureName.TicketManagement, featureRoles: FeatureRole.Manager)]
        [HttpDelete("delete")]
        public async Task<BaseResponse<bool>> DeleteAsyncAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ticketTypeService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
