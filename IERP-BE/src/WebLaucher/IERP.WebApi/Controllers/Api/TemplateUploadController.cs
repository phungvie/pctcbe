using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Common.Extensions;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/template-upload")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class TemplateUploadController : BaseApiController
    {
        private readonly ITemplateUploadService _templateUploadService;

        public TemplateUploadController(ITemplateUploadService templateUploadService)
        {
            _templateUploadService = templateUploadService;
        }

        /// <summary>
        /// Lấy danh sách biểu mẫu báo cáo
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="templateType"></param>
        /// <param name="searchKey"></param>
        /// <param name="periodId"></param>
        /// <param name="status"></param>
        /// <param name="approveDate"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="confirmedBy"></param>
        /// <param name="shoppingCenterId"></param>
        /// <returns></returns>
        [HttpGet("{templateType}/filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<TemplateUploadResultDto>>> FilterAsync(
            [FromRoute][Required] string templateType,
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] Guid? periodId,
            [FromQuery] string? status,
            [FromQuery] long? approveDate,
            [FromQuery] long? createdAt,
            [FromQuery] Guid? createdBy,
            [FromQuery] Guid? confirmedBy,
            [FromQuery] Guid? shoppingCenterId)
        {
            var response = new BaseResponse<IPagedResult<TemplateUploadResultDto>>
            {
                Data = await _templateUploadService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new TemplateUploadFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = templateType,
                        ReportPeriodId = periodId,
                        Status = status,
                        ApproveDate = approveDate.HasValue ? approveDate.FromUnixTimeStamp() : null,
                        CreatedAt = createdAt.HasValue ? createdAt.FromUnixTimeStamp() : null,
                        CreatedBy = createdBy,
                        ConfirmedBy = confirmedBy,
                        ShoppingCenterId = shoppingCenterId
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách biểu mẫu báo cáo
        /// </summary>
        /// <param name="templateType"></param>
        /// <param name="searchKey"></param>
        /// <param name="periodId"></param>
        /// <param name="status"></param>
        /// <param name="approveDate"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="confirmedBy"></param>
        /// <param name="shoppingCenterId"></param>
        /// <returns></returns>
        [HttpGet("{templateType}/get-all")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<TemplateUploadResultDto[]>> FilterAllAsync(
            [FromRoute][Required] string templateType,
            [FromQuery] string? searchKey,
            [FromQuery] Guid? periodId,
            [FromQuery] string? status,
            [FromQuery] long? approveDate,
            [FromQuery] long? createdAt,
            [FromQuery] Guid? createdBy,
            [FromQuery] Guid? confirmedBy,
            [FromQuery] Guid? shoppingCenterId)
        {
            var response = new BaseResponse<TemplateUploadResultDto[]>
            {
                Data = await _templateUploadService.FilterAsync(
                    new TemplateUploadFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = templateType,
                        ReportPeriodId = periodId,
                        Status = status,
                        ApproveDate = approveDate.HasValue ? approveDate.FromUnixTimeStamp() : null,
                        CreatedAt = createdAt.HasValue ? createdAt.FromUnixTimeStamp() : null,
                        CreatedBy = createdBy,
                        ConfirmedBy = confirmedBy,
                        ShoppingCenterId = shoppingCenterId
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết biểu mẫu báo cáo
        /// </summary>
        [HttpGet("{templateType}/{id:Guid}")]
        public async Task<BaseResponse<TemplateUploadDto>> GetAsync(string templateType, Guid id)
        {
            var response = new BaseResponse<TemplateUploadDto>
            {
                Data = await _templateUploadService.GetAsync(new TemplateUploadReqDto()
                {
                    Id = id,
                    TemplateType = templateType,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import biểu mẫu báo cáo
        /// </summary>
        [HttpPost("{templateType}/import")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> ImportDataAsync(
            [FromRoute][Required] string templateType,
            [FromForm][Required] UploadFileDto fileDto,
            [FromForm] Guid? periodId,
            [FromForm] long? approveDate,
            [FromQuery] Guid? shoppingCenterId)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.ImportDataAsync(new UploadReportRequest()
                {
                    Type = templateType,
                    FileDto = fileDto,
                    PeriodId = periodId,
                    ApproveDate = approveDate.HasValue ? approveDate.FromUnixTimeStamp() : null,
                    ShoppingCenterId = shoppingCenterId
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xác nhận biểu mẫu báo cáo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/confirm")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ConfirmTemplateAsync(
            [FromRoute] string templateType,
            EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.ConfirmTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = templateType
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hủy bỏ biểu mẫu báo cáo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/cancel")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> CancelTemplateAsync(
            [FromRoute] string templateType,
            EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.CancelTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = templateType,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt biểu mẫu báo cáo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/approve")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> ApproveTemplateAsync(
            [FromRoute] string templateType,
            EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.ApproveTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = templateType,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt nhiều biểu mẫu báo cáo
        /// </summary>
        /// <param name="dtos"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/approve-multi")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> ApproveMultiTemplateAsync(
            [FromRoute] string templateType,
            [FromRoute] bool isAllTemplate,
            List<Guid> dtos)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.ApproveMultiTemplateAsync(
                    templateType,
                    dtos,
                    isAllTemplate
                    ),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối biểu mẫu báo cáo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/refuse")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> RefuseTemplateAsync([FromRoute] string templateType, EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.RefuseTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = templateType,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối nhiều biểu mẫu báo cáo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{templateType}/refuse-multi")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> RefuseMultiTemplateAsync(
            [FromRoute] string templateType,
            [FromRoute] bool isAllTemplate,
            List<Guid> dtos)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _templateUploadService.RefuseMultiTemplateAsync(templateType,
                    dtos,
                    isAllTemplate),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải file dữ liệu import
        /// </summary>
        /// <param name="templateType"></param>
        /// <returns></returns>
        [HttpGet("{templateType}/{id:Guid}/export")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportDataAsync([FromRoute] string templateType, [FromRoute] Guid id)
        {
            var fileResult = await _templateUploadService.ExportDataAsync(new TemplateUploadReqDto()
            {
                Id = id,
                TemplateType = templateType,
            });
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Tải mẫu nhập liệu báo cáo
        /// </summary>
        /// <param name="templateType"></param>
        /// <returns></returns>
        [HttpGet("{templateType}/download")]
        [FeatureAuthorize(PermissionPropName.TemplateUpload, suffix: "Report", featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportTemplateAsync([FromRoute] string templateType)
        {
            var fileResult = await _templateUploadService.DownloadTemplateAsync(templateType, HttpContext.Request.Query.ToDictionary());
            return AttachmentResult(fileResult);
        }
    }
}
