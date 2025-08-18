using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.External;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Services.Implementations;

namespace IERP.WebApi.Controllers.Api
{

    [Authorize]
    [Route("api/report-khtc-company")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ReportKHTCCompanyController : BaseApiController
    {

        private readonly IReportCompanyService _reportCompanyService;
        
        public ReportKHTCCompanyController(IReportCompanyService reportCompanyService)
        {
            _reportCompanyService = reportCompanyService;
        }

        /// <summary>
        /// Lấy danh sách báo cáo KHTC13 mã công ty
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.ReportKHTCCompany, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<ReportCompanyDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<ReportCompanyDto>>
            {
                Data = await _reportCompanyService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new ReportCompanyFilterDto()
                    {
                        SearchKey = searchKey
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy chi tiết báo cáo KHTC13 mã công ty
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.ReportKHTCCompany, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<ReportCompanyDto>> GetAsync(Guid id)
        {
            var data = await _reportCompanyService.GetAsync(id);
            var response = new BaseResponse<ReportCompanyDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới báo cáo KHTC13 mã công ty
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.ReportKHTCCompany, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(ReportCompanyCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportCompanyService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật báo cáo KHTC13 mã công ty
        /// </summary>
        /// <returns></returns>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.ReportKHTCCompany, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(ReportCompanyUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportCompanyService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa báo cáo KHTC13 mã công ty
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete")]
        [FeatureAuthorize(FeatureName.ReportKHTCCompany, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _reportCompanyService.DeleteAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
