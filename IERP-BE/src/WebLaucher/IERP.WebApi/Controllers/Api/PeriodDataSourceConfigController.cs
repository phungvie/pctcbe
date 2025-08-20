using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.External;
using IERP.Application.Dtos.Respose;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.Enums;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/period-datasoure-config")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class PeriodDataSourceConfigController : ControllerBase
    {
        private readonly IPeriodDataSourceConfigService _periodResourceConfigService;

        public PeriodDataSourceConfigController(IPeriodDataSourceConfigService periodResourceConfigService)
        {
            _periodResourceConfigService = periodResourceConfigService;
        }

        /// <summary>
        /// Lấy danh sách phiên bản
        /// </summary>
        [HttpGet("{reportPeriodId:Guid}/versions")]
        [FeatureAuthorize(FeatureName.PeriodDataSourceConfig, featureRoles: new object[] { FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<VReportVersionDto[]>> GetAsync(Guid reportPeriodId)
        {
            var data = await _periodResourceConfigService.GetReportVersionAsync(reportPeriodId);
            var response = new BaseResponse<VReportVersionDto[]>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lưu KHTC01.Nguồn dữ liệu cho các năm
        /// </summary>
        [HttpPost("{reportPeriodId:Guid}")]
        [FeatureAuthorize(FeatureName.PeriodDataSourceConfig, featureRoles: new object[] { FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<bool>> SavePeriodDataSourceAsync(Guid reportPeriodId, PeriodDataSoureConfigDto[] dtos)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _periodResourceConfigService.SavePeriodDataSourceAsync(reportPeriodId, dtos),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy chi tiết KHTC01.Nguồn dữ liệu cho các năm
        /// </summary>
        [HttpGet("{reportPeriodId:Guid}")]
        [FeatureAuthorize(FeatureName.PeriodDataSourceConfig, featureRoles: new object[] { FeatureRole.View, FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<PeriodDataSoureConfigDto[]>> GetPeriodDataSourceAsync(Guid reportPeriodId)
        {
            var data = await _periodResourceConfigService.GetPeriodDataSourceAsync(reportPeriodId);
            var response = new BaseResponse<PeriodDataSoureConfigDto[]>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }
    }
}
