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
    [Route("api/company")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class CompanyController : BaseApiController
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        /// <summary>
        /// Danh sách mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<CompanyDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<CompanyDto>>
            {
                Data = await _companyService.FilterAsync(
                     new PagingDto(page, pageSize),
                    new CompanyFilterDto()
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
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<CompanyDto>> GetAsync(Guid id)
        {
            var data = await _companyService.GetAsync(id);
            var response = new BaseResponse<CompanyDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(CompanyCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _companyService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("update")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(CompanyUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _companyService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("import")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ImportAsync([FromForm][Required] UploadFileDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _companyService.ImportAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải template mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpPost("download")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Other)]
        public async Task<FileResult> DownloadTemplateAsync()
        {
            var fileResult = await _companyService.DownloadTemplateAsync();
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Xóa mã công ty nội bộ
        /// </summary>
        /// <returns></returns>
        [HttpDelete("delete")]
        [FeatureAuthorize(FeatureName.CompanyManagement, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _companyService.DeleteAsync(dto),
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
                Data = await _companyService.DeleteAllAsync(),
                IsSuccess = true
            };
            return response;
        }
    }
}
