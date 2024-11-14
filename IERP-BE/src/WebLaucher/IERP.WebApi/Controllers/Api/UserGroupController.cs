using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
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
    [ApiController]
    [Route("api/user-group")]
    [ServiceFilter(typeof(UserAcitve))]
    public class UserGroupController : BaseApiController
    {
        private readonly IUserGroupService _userGroupService;

        public UserGroupController(IUserGroupService userGroupService)
        {
            _userGroupService = userGroupService;
        }

        /// <summary>
        /// Lấy danh sách nhóm người dùng
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<UserGroupResultDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<UserGroupResultDto>>
            {
                Data = await _userGroupService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new FilterDto()
                    {
                        SearchKey = searchKey
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy thông tin chi tiết nhóm người dùng
        /// </summary>
        [HttpGet("{id:Guid}")]
        public async Task<BaseResponse<UserGroupDto>> GetAsync([FromRoute] Guid id)
        {
            var response = new BaseResponse<UserGroupDto>
            {
                Data = await _userGroupService.GetAsync(id),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới nhóm người dùng
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.UserGroupManagement, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> CreateAsync(UserGroupCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userGroupService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật nhóm người dùng
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.UserGroupManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(UserGroupUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userGroupService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xoá nhóm người dùng
        /// </summary>
        [HttpDelete("delete")]
        [FeatureAuthorize(FeatureName.UserGroupManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userGroupService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
