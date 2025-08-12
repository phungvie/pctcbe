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
    [Route("api/department")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class DepartmentController : BaseApiController
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Danh sách phòng ban cty
        /// </summary>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<DepartmentDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<DepartmentDto>>
            {
                Data = await _departmentService.FilterAsync(
                     new PagingDto(page, pageSize),
                    new DepartmentFilterDto()
                    {
                        SearchKey = searchKey
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy chi tiết mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:Guid}")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<DepartmentDto>> GetAsync(Guid id)
        {
            var data = await _departmentService.GetAsync(id);
            var response = new BaseResponse<DepartmentDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới phòng ban cty
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(DepartmentCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _departmentService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("update")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(DepartmentUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _departmentService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa mã phòng ban cty
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _departmentService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa tất cả mã phòng ban cty
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete-all")]
        //[FeatureAuthorize(FeatureName.DepartmentManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAllAsync()
        {
            var response = new BaseResponse<bool>
            {
                Data = await _departmentService.DeleteAllAsync(),
                IsSuccess = true
            };
            return response;
        }
    }
}
