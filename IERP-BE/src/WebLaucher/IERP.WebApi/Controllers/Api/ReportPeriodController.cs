using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
using IERP.Common.Models.External;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/report-period")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ReportPeriodController : BaseApiController
    {
        private readonly IReportPeriodService _reportPeriodService;

        public ReportPeriodController(IReportPeriodService reportPeriodService)
        {
            _reportPeriodService = reportPeriodService;
        }

        /// <summary>
        /// Lấy danh sách kỳ báo cáo theo năm
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet("{periodType}/filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<ReportPeriodDto>>> FilterAsync(
            [FromRoute] string periodType,
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] int? year,
            [FromQuery] string? bpcVersion)
        {
            var response = new BaseResponse<IPagedResult<ReportPeriodDto>>
            {
                Data = await _reportPeriodService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new ReportPeriodFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = periodType,
                        Year = year,
                        BPCVersion = bpcVersion
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách kỳ báo cáo theo năm không check phân quyền
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet("{periodType}/filter-without-permission/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<ReportPeriodDto>>> FilterWithoutPermissionAsync(
            [FromRoute] string periodType,
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] int? year,
            [FromQuery] string? bpcVersion)
        {
            var response = new BaseResponse<IPagedResult<ReportPeriodDto>>
            {
                Data = await _reportPeriodService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new ReportPeriodFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = periodType,
                        Year = year,
                        BPCVersion = bpcVersion
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đóng/Mở kỳ báo cáo BCQT
        /// </summary>
        [HttpPut("{periodType}/change-activity")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportPeriodService.ChangeActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đóng/Mở kỳ báo cáo KHTC
        /// </summary>
        [HttpPut("{periodType}/change-khtc-activity")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeKHTCActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportPeriodService.ChangeKHTCActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật BPCVersion cho kỳ báo cáo
        /// </summary>
        [HttpPut("{periodType}/change-bpc-version")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeBPCVersionAsync(ReportPeriodBPCVersionUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportPeriodService.ChangeBPCVersionAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Đóng/Mở kỳ báo cáo BCQTVH
        /// </summary>
        [HttpPut("{periodType}/change-bcqtvh-activity")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeBCQTVHActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportPeriodService.ChangeBCQTVHActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }
        /// <summary>
        /// Đóng/Mở kỳ báo cáo UKQKD
        /// </summary>
        [HttpPut("{periodType}/change-ukqkd-activity")]
        [FeatureAuthorize(PermissionPropName.ReportPeriod, prefix: "ReportPeriodOf", featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ChangeUKQKDActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportPeriodService.ChangeUKQKDActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
