using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Interfaces;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Services.Implementations;
using IERP.Common.Extensions;

namespace IERP.WebApi.Controllers.Api
{
    [Route("api/financial-plan")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class FinancialPlanController : BaseApiController
    {
        private readonly IFinancialPlanService _financialPlanService;

        public FinancialPlanController(IFinancialPlanService financialPlanService)
        {
            _financialPlanService = financialPlanService;
        }

        /// <summary>
        /// Lấy danh sách lịch sử xuất file KHTC
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="reportDate"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<FinancialPlanExportHistoryDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] string? reportDate,
            [FromQuery] long? fromDate,
            [FromQuery] long? toDate,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<FinancialPlanExportHistoryDto>>
            {
                Data = await _financialPlanService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new FinancialPlanExportHistoryFilterDto()
                    {
                        SearchKey = searchKey,
                        ReportDate = reportDate.FromIso8601String(),
                        FromDate = fromDate.FromUnixTimeStamp(),
                        ToDate = toDate.FromUnixTimeStamp(),
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Xác nhận file xuất Kế hoạch tài chính
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ConfirmAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _financialPlanService.ConfirmAsync(new EntityDto()
                {
                    Id = dto.Id,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hủy bỏ file xuất Kế hoạch tài chính
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("cancel")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CancelAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _financialPlanService.CancelAsync(new EntityDto()
                {
                    Id = dto.Id,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt file xuất Kế hoạch tài chính
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("approve")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ApproveAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _financialPlanService.ApproveAsync(new EntityDto()
                {
                    Id = dto.Id
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối file xuất Kế hoạch tài chính
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("refuse")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> RefuseAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _financialPlanService.RefuseAsync(new EntityDto()
                {
                    Id = dto.Id
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải file Kế hoạch tài chính 
        /// </summary>
        [HttpGet("{id}/download")]
        [FeatureAuthorize(FeatureName.FinancialPlanExportHistory, featureRoles: FeatureRole.View)]
        public async Task<FileResult> DownloadAsync([FromRoute] Guid id)
        {
            var fileResult = await _financialPlanService.DownloadAsync(new EntityDto()
            {
                Id = id
            });
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Xuất file báo cáo Kế hoạch tài chính
        /// </summary>
        /// <returns></returns>
        [HttpGet("export")]
        [FeatureAuthorize(FeatureName.ReportFinancialPlan, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportDataAsync(
            [FromQuery][Required] int year,
            [FromQuery][Required] int month,
            [FromQuery][Required] int beginYear)
        {
            var fileResult = await _financialPlanService.ExportDataAsync(new DateTime(year, month, 1), beginYear);
            return AttachmentResult(fileResult);
        }
    }
}
