using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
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
    [Route("api/footfall")]
    [ApiController]
    [Authorize]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class FootfallController : BaseApiController
    {
        private readonly IFootfallService _vH02FootfallService;

        public FootfallController(IFootfallService vH02FootfallService)
        {
            _vH02FootfallService = vH02FootfallService;
        }

        /// <summary>
        /// Lấy danh sách dữ liệu VH.02.Footfall
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="fromDate"></param>
		/// <param name="toDate"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<VH02FootfallDetailDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] long? fromDate,
            [FromQuery] long? toDate,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<VH02FootfallDetailDto>>
            {
                Data = await _vH02FootfallService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new VH02FootfallFilterDto()
                    {
                        SearchKey = searchKey,
                        FromDate = fromDate,
                        ToDate = toDate,
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy báo cáo tổng danh sách dữ liệu VH.02.Footfall
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [HttpGet("overview/filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<VH02FootfallDetailOverviewDto>>> FilterOverviewAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] long? fromDate,
            [FromQuery] long? toDate)
        {
            var response = new BaseResponse<IPagedResult<VH02FootfallDetailOverviewDto>>
            {
                Data = await _vH02FootfallService.FilterOverviewAsync(
                    new PagingDto(page, pageSize),
                    new VH02FootfallOverviewFilterDto()
                    {
                        SearchKey = searchKey,
                        FromDate = fromDate,
                        ToDate = toDate
                    }),
                IsSuccess = true,
            };
            return response;
        }

        /// <summary>
        /// Chi tiết dữ liệu VH.02.Footfall
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<VH02FootfallDetailDto>> GetAsync(Guid id)
        {
            var data = await _vH02FootfallService.GetAsync(id);
            var response = new BaseResponse<VH02FootfallDetailDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
		/// Tạo mới dữ liệu VH.02.Footfall
		/// </summary>
		[HttpPost("create")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> CreateAsync(VH02FootfallDetailCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _vH02FootfallService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
		/// Cập nhật dữ liệu VH.02.Footfall
		/// </summary>
		[HttpPut("update")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> UpdateAsync(VH02FootfallDetailUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _vH02FootfallService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
		/// Hoàn tất dữ liệu VH.02.Footfall
		/// </summary>
		[HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> CompleteAsync(Guid[] dtos)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _vH02FootfallService.CompleteAsync(dtos),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
		/// Từ chối dữ liệu VH.02.Footfall
		/// </summary>
		[HttpPut("reject")]
        [FeatureAuthorize(FeatureName.VH02FFReport, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> RejectAsync(Guid[] dtos)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _vH02FootfallService.RejectAsync(dtos),
                IsSuccess = true
            };
            return response;
        }
    }
}
