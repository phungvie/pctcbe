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
    [Route("api/industry-quit-ratio")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class IndustryQuitRatioController : BaseApiController
    {
        private readonly IIndustryQuitRatioService _industryQuitRatioService;

        public IndustryQuitRatioController(IIndustryQuitRatioService industryQuitRatioService)
        {
            _industryQuitRatioService = industryQuitRatioService;
        }

        /// <summary>
        /// Lấy danh sách tỷ lệ nghỉ việc ngành
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.NS02IndustryRate, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<IndustryQuitRatioDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] int? year)
        {
            var response = new BaseResponse<IPagedResult<IndustryQuitRatioDto>>
            {
                Data = await _industryQuitRatioService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new IndustryQuitRatioFilterDto()
                    {
                        SearchKey = searchKey,
                        Year = year
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin tỷ lệ nghỉ việc ngành
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.NS02IndustryRate, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IndustryQuitRatioDto>> GetAsync(Guid id)
        {
            var data = await _industryQuitRatioService.GetAsync(id);
            var response = new BaseResponse<IndustryQuitRatioDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật tỷ lệ nghỉ việc ngành
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.NS02IndustryRate, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(IndustryQuitRatioUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _industryQuitRatioService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Sinh dữ liệu tỷ lệ nghỉ việc ngành
        /// </summary>
        [HttpPut("generation/{year:int}")]
        [FeatureAuthorize(FeatureName.NS02IndustryRate, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> GenerationAsync([FromRoute] int year)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _industryQuitRatioService.GenerationAsync(year),
                IsSuccess = true
            };
            return response;
        }
    }
}
