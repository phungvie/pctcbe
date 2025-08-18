using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.Enums;
using System.ComponentModel.DataAnnotations;
using IERP.Common.Extensions;
using IERP.Core.Entities.Common;
using System.Runtime.InteropServices;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiController]
    [Route("api/cash-outflow")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class CashOutflowController : BaseApiController
    {
        private readonly ICashOutflowService _cashOutflowService;

        public CashOutflowController(ICashOutflowService cashOutflowService)
        {
            _cashOutflowService = cashOutflowService;
        }

        /// <summary>
        /// Lấy danh sách biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="type"></param>
        /// <param name="searchKey"></param>
        /// <param name="periodId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<CashOutflowResultDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] Guid? periodId,
            [FromQuery] Guid? createdUserId,
            [FromQuery] Guid? shoppingCentreId,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<CashOutflowResultDto>>
            {
                Data = await _cashOutflowService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new CashOutflowFilterDto()
                    {
                        SearchKey = searchKey,
                        Type = TemplateUploadType.KHTC07v2.ToString(),
                        CreatedUserId = createdUserId,
                        ReportPeriodId = periodId,
                        ShoppingCentreId = shoppingCentreId,
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        [HttpGet("{id:Guid}")]
        public async Task<BaseResponse<CashOutflowDto>> GetAsync(Guid id)
        {
            var response = new BaseResponse<CashOutflowDto>
            {
                Data = await _cashOutflowService.GetAsync(new TemplateUploadReqDto()
                {
                    Id = id,
                    TemplateType = TemplateUploadType.KHTC07v2.ToString()
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        [HttpPost("import")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> ImportDataAsync(
            [FromForm][Required] UploadFileDto fileDto,
            [FromForm][Required] Guid? shoppingCentreId,
            [FromForm] Guid? periodId,
            [FromForm] Guid? assignedTo)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cashOutflowService.ImportDataAsync(new UploadCashOutflowRequest()
                {
                    Type = TemplateUploadType.KHTC07v2.ToString(),
                    FileDto = fileDto,
                    PeriodId = periodId,
                    ShoppingCentreId = shoppingCentreId,
                    AssignedTo = assignedTo
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xác nhận biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ConfirmTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cashOutflowService.ConfirmTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = TemplateUploadType.KHTC07v2.ToString()
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hủy bỏ biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("cancel")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> CancelTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cashOutflowService.CancelTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = TemplateUploadType.KHTC07v2.ToString()
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("approve")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> ApproveTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cashOutflowService.ApproveTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = TemplateUploadType.KHTC07v2.ToString()
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối biểu mẫu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("refuse")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> RefuseTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _cashOutflowService.RefuseTemplateAsync(new TemplateUploadReqDto()
                {
                    Id = dto.Id,
                    TemplateType = TemplateUploadType.KHTC07v2.ToString()
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải file dữ liệu import KHTC07. Dòng chi BQL
        /// </summary>
        /// <returns></returns>
        [HttpGet("{id:Guid}/export")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportDataAsync([FromRoute] Guid id)
        {
            var fileResult = await _cashOutflowService.ExportDataAsync(new TemplateUploadReqDto()
            {
                Id = id,
                TemplateType = TemplateUploadType.KHTC07v2.ToString()
            });
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Tải mẫu nhập liệu báo cáo KHTC07. Dòng chi BQL
        /// </summary>
        /// <returns></returns>
        [HttpGet("download")]
        [FeatureAuthorize(FeatureName.CashOutflow, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportTemplateAsync()
        {
            var fileResult = await _cashOutflowService.DownloadTemplateAsync(TemplateUploadType.KHTC07v2.ToString(), HttpContext.Request.Query.ToDictionary());
            return AttachmentResult(fileResult);
        }
    }
}
