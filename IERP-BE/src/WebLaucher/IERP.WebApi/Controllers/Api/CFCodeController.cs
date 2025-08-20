using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Common.Models.Common;

namespace IERP.WebApi.Controllers.Api
{
    //[Authorize]
    [ApiController]
    [Route("api/cfcode")]
    //[ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class CFCodeController : BaseApiController
    {
        private readonly ICFCodeService _cfCodeService;

        public CFCodeController(ICFCodeService cfCodeService)
        {
            _cfCodeService = cfCodeService;
        }

        /// <summary>
        /// Lấy danh sách CF Code
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <param name="cfGroup"></param>
        /// <returns></returns>
        [HttpGet("{type}/filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(PermissionPropName.CFCodeType, prefix: "CFCode", featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<CFCodeDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromRoute] string type,
            [FromQuery] string? searchKey,
            [FromQuery] string? cfGroup)
        {
            var response = new BaseResponse<IPagedResult<CFCodeDto>>
            {
                Data = await _cfCodeService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new CFCodeFilterDto()
                    {
                        Type = type,
                        SearchKey = searchKey,
                        CFGroup = cfGroup
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết CF Code
        /// </summary>
        [HttpGet("{type}/{id:Guid}")]
        [FeatureAuthorize(PermissionPropName.CFCodeType, prefix: "CFCode", featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<CFCodeDto>> GetAsync([FromRoute] Guid id, [FromRoute] string type)
        {
            var response = new BaseResponse<CFCodeDto>
            {
                Data = await _cfCodeService.GetAsync(new EntityTypeDto()
                {
                    Id = id,
                    Type = type
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới CF Code
        /// </summary>
        [HttpPut("{type}/create")]
        [FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> CreateAsync(CFCodeCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cfCodeService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Cập nhật CF Code
        /// </summary>
        [HttpPut("{type}/update")]
        [FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(CFCodeUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cfCodeService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa mã CF Code
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpDelete("{type}/delete")]
        [FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto, [FromRoute] string type)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cfCodeService.DeleteAsync(new EntityTypeDto()
                {
                    Id = dto.Id,
                    Type = type
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import CF Code
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("{type}/import")]
        [FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ImportAsync([FromForm] UploadFileDto dto, [FromRoute] string type)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cfCodeService.ImportAsync(type, dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải biểu mẫu import
        /// </summary>
        /// <returns></returns>
        [HttpGet("{type}/download")]
        //[FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Other)]
        public async Task<FileResult> DownloadTemplateAsync()
        {
            var fileResult = await _cfCodeService.DownloadTemplateAsync();
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Xoá tất cả cf code
        /// </summary>
        /// <returns></returns>
        [HttpDelete("{type}/delete-all")]
        [FeatureAuthorize(FeatureName.CFCodeCustom, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAllAsync([FromRoute] string type)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cfCodeService.DeleteAllAsync(type),
                IsSuccess = true
            };
            return response;
        }
    }
}
