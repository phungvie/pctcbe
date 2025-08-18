using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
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
    [Route("api/shopping-centre")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ShoppingCentreController : BaseApiController
    {
        private readonly IShoppingCentreService _shoppingCentreService;

        public ShoppingCentreController(IShoppingCentreService shoppingCentreService)
        {
            _shoppingCentreService = shoppingCentreService;
        }

        /// <summary>
        /// Lấy danh sách trung tâm thương mại
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="openingFromDate"></param>
        /// <param name="openingToDate"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.ShoppingCentre, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<ShoppingCentreDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] long? openingFromDate,
            [FromQuery] long? openingToDate)
        {
            var response = new BaseResponse<IPagedResult<ShoppingCentreDto>>
            {
                Data = await _shoppingCentreService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new ShoppingCentreFilterDto()
                    {
                        SearchKey = searchKey,
                        OpeningFromDate = openingFromDate,
                        OpeningToDate = openingToDate
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin trung tâm thương mại
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.ShoppingCentre, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<ShoppingCentreDto>> GetAsync(Guid id)
        {
            var data = await _shoppingCentreService.GetAsync(id);
            var response = new BaseResponse<ShoppingCentreDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật trung tâm thương mại
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.ShoppingCentre, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(ShoppingCentreUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _shoppingCentreService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách trung tâm thương mại theo phân quyền dữ liệu
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="openingFromDate"></param>
        /// <param name="openingToDate"></param>
        /// <returns></returns>
        [HttpGet("filter-with-permission/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<ShoppingCentreDto>>> FilterWithDataPermissionAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] long? openingFromDate,
            [FromQuery] long? openingToDate,
            [FromQuery] Guid? userId)
        {
            var response = new BaseResponse<IPagedResult<ShoppingCentreDto>>
            {
                Data = await _shoppingCentreService.FilterWithDataPermissionAsync(
                    new PagingDto(page, pageSize),
                    new ShoppingCentreFilterDto()
                    {
                        SearchKey = searchKey,
                        OpeningFromDate = openingFromDate,
                        OpeningToDate = openingToDate,
                        UserId = userId
                    }),
                IsSuccess = true
            };
            return response;
        }
    }
}
