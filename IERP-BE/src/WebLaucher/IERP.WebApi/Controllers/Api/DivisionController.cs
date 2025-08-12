using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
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
    [Route("api/division")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class DivisionController : BaseApiController
    {
        private readonly IDivisionService _divisionService;

        public DivisionController(IDivisionService divisionService)
        {
            _divisionService = divisionService;
        }

        /// <summary>
        /// Danh sách bộ phận cty
        /// </summary>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<DivisionDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<DivisionDto>>
            {
                Data = await _divisionService.FilterAsync(
                     new PagingDto(page, pageSize),
                    new DivisionFilterDto()
                    {
                        SearchKey = searchKey
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy chi tiết bộ phận công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:Guid}")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<DivisionDto>> GetAsync(Guid id)
        {
            var data = await _divisionService.GetAsync(id);
            var response = new BaseResponse<DivisionDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới bộ phận cty
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(DivisionCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _divisionService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật bộ phận công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("update")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(DivisionUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _divisionService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa mã bộ phận cty
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _divisionService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa tất cả mã phòng ban cty
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete-all")]
        //[FeatureAuthorize(FeatureName.DivisionManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAllAsync()
        {
            var response = new BaseResponse<bool>
            {
                Data = await _divisionService.DeleteAllAsync(),
                IsSuccess = true
            };
            return response;
        }
    }
}
