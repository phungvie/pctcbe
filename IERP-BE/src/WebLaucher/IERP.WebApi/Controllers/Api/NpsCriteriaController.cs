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
    [Route("api/nps-criteria")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class NpsCriteriaController : BaseApiController
    {
        private readonly INpsCriteriaService _npsCriteriaService;

        public NpsCriteriaController(INpsCriteriaService npsCriteriaService)
        {
            _npsCriteriaService = npsCriteriaService;
        }

        /// <summary>
        /// Lấy danh sách chỉ số NPS
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<NpsCriteriaDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<NpsCriteriaDto>>
            {
                Data = await _npsCriteriaService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new NpsCriteriaFilterDto()
                    {
                        SearchKey = searchKey,
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin chỉ số NPS
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<NpsCriteriaDto>> GetAsync(Guid id)
        {
            var data = await _npsCriteriaService.GetAsync(id);
            var response = new BaseResponse<NpsCriteriaDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới chỉ số NPS
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> CreateAsync(NpsCriteriaCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _npsCriteriaService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật chỉ số NPS
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(NpsCriteriaUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _npsCriteriaService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hoàn tất chỉ số NPS
        /// </summary>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CompleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _npsCriteriaService.CompleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Áp dụng/Không áp dụng chỉ số NPS
        /// </summary>
        [HttpPut("change-activity")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _npsCriteriaService.ChangeActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xoá chỉ số NPS
        /// </summary>
        [HttpDelete("delete")]
        [FeatureAuthorize(FeatureName.QTDA04NPS, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsyncAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _npsCriteriaService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
