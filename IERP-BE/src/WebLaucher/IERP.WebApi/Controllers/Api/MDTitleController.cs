using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/mdTitle")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class MDTitleController : BaseApiController
    {
        private readonly IMdTitleService _mdTitleService;

        public MDTitleController(IMdTitleService mdTitleService)
        {
            _mdTitleService = mdTitleService;
        }

        /// <summary>
        /// Lấy danh sách câu hỏi khảo sát
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        //[FeatureAuthorize(FeatureName.MdTitleManager, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<MdTitleDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] bool? isActive)
        {
            var response = new BaseResponse<IPagedResult<MdTitleDto>>
            {
                Data = (IPagedResult<MdTitleDto>)await _mdTitleService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new MdTitleFilterDto()
                    {
                        SearchKey = searchKey,
                        IsActive = isActive
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy chi tiết mã chức danh
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:Guid}")]
        //[FeatureAuthorize(FeatureName.MdTitleManager, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<MdTitleDto>> GetAsync(Guid id)
        {
            var data = await _mdTitleService.GetAsync(id);
            var response = new BaseResponse<MdTitleDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới chức danh
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        //[FeatureAuthorize(FeatureName.MdTitleManager, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(MdTitleCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _mdTitleService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật chức danh
        /// </summary>
        /// <returns></returns>
        [HttpPost("update")]
        //[FeatureAuthorize(FeatureName.MdTitleManager, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(MdTitleUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _mdTitleService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa chức danh
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete")]
        //[FeatureAuthorize(FeatureName.MdTitleManager, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _mdTitleService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
