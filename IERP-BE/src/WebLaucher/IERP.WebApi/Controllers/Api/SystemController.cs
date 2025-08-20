using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Services.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IERP.WebApi.Controllers.Api
{
	[Authorize]
	[Route("api/system")]
	[ApiController]
	[ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class SystemController : ControllerBase
	{
		private readonly ISystemService _systemService;

		public SystemController(ISystemService systemService)
		{
			_systemService = systemService ;
		}
		/// <summary>
		/// Lấy danh sách 
		/// </summary>
		/// <param name="page"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		[HttpGet("filter/{page:int}/{pageSize:int}")]
		//[FeatureAuthorize(FeatureName.SystemManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<IPagedResult<SystemDto>>> FilterAsync(
			[FromRoute] int page,
			[FromRoute] int pageSize)
		{
			var response = new BaseResponse<IPagedResult<SystemDto>>
			{
				Data = await _systemService.FilterAsync(
					new PagingDto(page, pageSize)),
				IsSuccess = true
			};
			return response;
		}
		/// <summary>
		/// Tạo mới 
		/// </summary>
		/// <returns></returns>
		[HttpPost("create")]
		//[FeatureAuthorize(FeatureName.SystemManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<bool>> CreateAsync(SystemCreateDto dto)
		{
			var response = new BaseResponse<bool>
			{
				Data = await _systemService.CreateAsync(dto),
				IsSuccess = true
			};
			return response;
		}
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("{id:Guid}")]
		//[FeatureAuthorize(FeatureName.SystemManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<SystemDto>> GetAsync(Guid id)
		{
			var data = await _systemService.GetAsync(id);
			var response = new BaseResponse<SystemDto>
			{
				Data = data,
				IsSuccess = true
			};
			return response;
		}
		/// <summary>
		/// Cập nhật 
		/// </summary>
		/// <returns></returns>
		[HttpPost("update")]
		//[FeatureAuthorize(FeatureName.SystemManagement, featureRoles: FeatureRole.Manager)]
		public async Task<BaseResponse<bool>> UpdateAsync(SystemUpdateDto dto)
		{
			var response = new BaseResponse<bool>
			{
				Data = await _systemService.UpdateAsync(dto),
				IsSuccess = true
			};
			return response;
		}
		/// <summary>
		/// Xóa bằng id
		/// </summary>
		/// <returns></returns>
		[HttpDelete("delete")]
		//[FeatureAuthorize(FeatureName.SystemManagement, featureRoles: FeatureRole.Manager)]
		public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
		{
			var response = new BaseResponse<bool>
			{
				Data = await _systemService.DeleteAsync(dto),
				IsSuccess = true
			};
			return response;
		}
		/// <summary>
		/// Xóa tất cả mã công ty nội bộ
		/// </summary>
		/// <returns></returns>
		[HttpDelete("delete-all")]
		[FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Manager)]
		public async Task<BaseResponse<bool>> DeleteAllAsync()
		{
			var response = new BaseResponse<bool>
			{
				Data = await _systemService.DeleteAllAsync(),
				IsSuccess = true
			};
			return response;
		}
	}
}
