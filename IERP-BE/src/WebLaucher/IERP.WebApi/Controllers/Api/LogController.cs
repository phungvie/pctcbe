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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IERP.WebApi.Controllers.Api
{
	[Authorize]
	[Route("api/log")]
	[ApiController]
	[ServiceFilter(typeof(UserAcitve))]
	public class LogController : ControllerBase
	{
		private readonly ILogService _logService;

		public LogController(ILogService logService)
		{
			_logService = logService;
		}
		/// <summary>
		/// Danh sách 
		/// </summary>
		/// <returns></returns>
		[HttpGet("filter/{page:int}/{pageSize:int}")]
		//[FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<IPagedResult<LogDto>>> FilterAsync(
			[FromRoute] int page,
			[FromRoute] int pageSize)
		{
			var response = new BaseResponse<IPagedResult<LogDto>>
			{
				Data = await _logService.FilterAsync(
					new PagingDto(page, pageSize)),
				IsSuccess = true
			};
			return response;
		}

		/// <summary>
		/// Xóa theo mã
		/// </summary>
		/// <returns></returns>
		[HttpDelete("delete")]
		//[FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
		{
			var response = new BaseResponse<bool>
			{
				Data = await _logService.DeleteAsync(dto),
				IsSuccess = true
			};
			return response;
		}

		/// <summary>
		/// Xóa toàn bộ
		/// </summary>
		/// <returns></returns>
		[HttpDelete("delete-all")]
		//[FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.View)]
		public async Task<BaseResponse<bool>> DeleteAllAsync()
		{
			var response = new BaseResponse<bool>
			{
				Data = await _logService.DeleteAllAsync(),
				IsSuccess = true
			};
			return response;
		}
	}
}
