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
    [Route("api/rating")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class RatingPointController : BaseApiController
    {
        private readonly IRatingPointService _ratingPointService;

        public RatingPointController(IRatingPointService ratingPointService)
        {
            _ratingPointService = ratingPointService;
        }

        /// <summary>
        /// Lấy danh sách thang điểm khảo sát
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<RatingPointDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] string? type,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<RatingPointDto>>
            {
                Data = await _ratingPointService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new RatingPointFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = type,
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin thang điểm khảo sát
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<RatingPointDto>> GetAsync(Guid id)
        {
            var user = await _ratingPointService.GetAsync(id);
            var response = new BaseResponse<RatingPointDto>
            {
                Data = user,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới thang điểm khảo sát
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> CreateAsync(RatingPointCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingPointService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật thang điểm khảo sát
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(RatingPointUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingPointService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hoàn tất thang điểm khảo sát
        /// </summary>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CompleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingPointService.CompleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Áp dụng/Không áp dụng thang điểm khảo sát
        /// </summary>
        [HttpPut("change-activity")]
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingPointService.ChangeActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xoá thang điểm khảo sát
        /// </summary>
        [FeatureAuthorize(FeatureName.QTDA01Rating, featureRoles: FeatureRole.Manager)]
        [HttpDelete("delete")]
        public async Task<BaseResponse<bool>> DeleteAsyncAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _ratingPointService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
