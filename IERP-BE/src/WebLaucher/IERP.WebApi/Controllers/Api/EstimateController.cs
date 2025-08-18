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
    [Route("api/estimate")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class EstimateController : BaseApiController
    {
        private readonly IEstimateService _estimateService;

        public EstimateController(IEstimateService estimateService)
        {
            _estimateService = estimateService;
        }

        /// <summary>
        /// Lấy danh sách lịch sử xuất file UKQKD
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
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<EstimateExportHistoryDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] string? reportDate,
            [FromQuery] long? fromDate,
            [FromQuery] long? toDate,
            [FromQuery] string? status)
        {
            int? reportYear = null;

            // Chuyển đổi reportDate từ string thành int nếu có
            if (!string.IsNullOrEmpty(reportDate) && int.TryParse(reportDate, out int year))
            {
                reportYear = year;  // Lưu năm nếu chuỗi là một năm hợp lệ
            }

            var response = new BaseResponse<IPagedResult<EstimateExportHistoryDto>>
            {
                Data = await _estimateService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new EstimateExportHistoryFilterDto()
                    {
                        SearchKey = searchKey,
                        ReportDate = reportYear,
                        FromDate = fromDate.FromUnixTimeStamp(),
                        ToDate = toDate.FromUnixTimeStamp(),
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Xác nhận file xuất Ước KQKD
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ConfirmAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _estimateService.ConfirmAsync(new EntityDto()
                {
                    Id = dto.Id,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hủy bỏ file xuất Ước KQKD
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("cancel")]
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CancelAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _estimateService.CancelAsync(new EntityDto()
                {
                    Id = dto.Id,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt file xuất Ước KQKD
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("approve")]
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> ApproveAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _estimateService.ApproveAsync(new EntityDto()
                {
                    Id = dto.Id
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối file xuất Ước KQKD
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("refuse")]
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> RefuseAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _estimateService.RefuseAsync(new EntityDto()
                {
                    Id = dto.Id
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải file Ước KQKD 
        /// </summary>
        [HttpGet("{id}/download")]
        [FeatureAuthorize(FeatureName.EstimateExportHistory, featureRoles: FeatureRole.View)]
        public async Task<FileResult> DownloadAsync([FromRoute] Guid id)
        {
            var fileResult = await _estimateService.DownloadAsync(new EntityDto()
            {
                Id = id
            });
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Xuất file báo cáo Ước KQKD
        /// </summary>
        /// <returns></returns>
        [HttpGet("export")]
        [FeatureAuthorize(FeatureName.ReportEstimate, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportDataAsync()
        {
             int year = DateTime.Now.Year;
             int month = DateTime.Now.Month;
             int day = DateTime.Now.Day;
        
            var fileResult = await _estimateService.ExportDataAsync(new DateTime(year, month, day));
            return AttachmentResult(fileResult);
        }
    }
}
