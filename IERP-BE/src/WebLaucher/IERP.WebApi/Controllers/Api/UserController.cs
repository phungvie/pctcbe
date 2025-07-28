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
    [Route("api/user")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Lấy danh sách thông tin người dùng
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="status"></param>
        /// <param name="userGroupId"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<UserResultDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] string? status,
            [FromQuery] Guid? userGroupId)
        {
            var response = new BaseResponse<IPagedResult<UserResultDto>>
            {
                Data = await _userService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new UserFilterDto()
                    {
                        SearchKey = searchKey,
                        Status = status,
                        UserGroupId = userGroupId
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin người dùng
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<UserDto>> GetAsync(Guid id)
        {
            var user = await _userService.GetAsync(id);
            var response = new BaseResponse<UserDto>
            {
                Data = user,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới tài khoản người dùng
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> CreateAsync(UserCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật tài khoản người dùng
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(UserUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đặt lại mật khẩu người dùng
        /// </summary>
        //[Authorize]
        [HttpPut("reset-password")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<PasswordResultDto>> ResetPassword(EntityDto dto)
        {
            var response = new BaseResponse<PasswordResultDto>
            {
                Data = await _userService.ResetPasswordAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Thay đổi trạng thái người dùng
        /// </summary>
        [HttpPut("change-activity")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userService.ChangeActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Thay đổi phân quyền dữ liệu
        /// </summary>
        [HttpGet("{id:Guid}/data-permission")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<UserDataPermissionResultDto>> GetUserDataPermissionAsync([FromRoute] Guid id)
        {
            var response = new BaseResponse<UserDataPermissionResultDto>
            {
                Data = await _userService.GetUserDataPermissionAsync(id),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Thay đổi phân quyền dữ liệu
        /// </summary>
        [HttpPut("data-permission")]
        [FeatureAuthorize(FeatureName.UserManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateUserDataPermissionAsync(UserDataPermissionResultDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _userService.UpdateUserDataPermissionAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách thông tin người dùng
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter-without-permission/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<UserShortDto>>> FilterWithoutPermissionAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<UserShortDto>>
            {
                Data = await _userService.FilterWithoutPermissionAsync(
                    new PagingDto(page, pageSize),
                    new FilterDto()
                    {
                        SearchKey = searchKey,
                    }),
                IsSuccess = true
            };
            return response;
        }
    }
}
