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
    [Route("api/rating-coefficient")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class RatingCoefficientController : BaseApiController
    {
        private readonly IRatingCoefficientService _ratingCoefficientService;

        public RatingCoefficientController(IRatingCoefficientService ratingCoefficientService)
        {
            _ratingCoefficientService = ratingCoefficientService;
        }

        /// <summary>
        /// Lấy danh sách hệ số đánh giá
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.RatingCoefficientManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<RatingCoefficientDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize)
        {
            var response = new BaseResponse<IPagedResult<RatingCoefficientDto>>
            {
                Data = await _ratingCoefficientService.FilterAsync(
                    new PagingDto(page, pageSize)),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin hệ số đánh giá
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.RatingCoefficientManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<RatingCoefficientDto>> GetAsync(Guid id)
        {
            var data = await _ratingCoefficientService.GetAsync(id);
            var response = new BaseResponse<RatingCoefficientDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới hệ số đánh giá
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.RatingCoefficientManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(RatingCoefficientCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingCoefficientService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật hệ số đánh giá
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.RatingCoefficientManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(RatingCoefficientUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingCoefficientService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xoá hệ số đánh giá
        /// </summary>
        [FeatureAuthorize(FeatureName.RatingCoefficientManagement, featureRoles: FeatureRole.Manager)]
        [HttpDelete("delete")]
        public async Task<BaseResponse<bool>> DeleteAsyncAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingCoefficientService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
