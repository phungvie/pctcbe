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

namespace IERP.WebApi.Controllers.Api
{
    [Route("api/survey-result")]
    [ApiController]
    [Authorize]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class SurveyResultController : BaseApiController
    {
        private readonly ISurveyResultService _surveyResultService;

        public SurveyResultController(ISurveyResultService surveyResultService)
        {
            _surveyResultService = surveyResultService;
        }

        /// <summary>
        /// Lấy danh sách biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="type"></param>
        /// <param name="searchKey"></param>
        /// <param name="periodId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<TemplateUploadResultDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] Guid? periodId,
            [FromQuery] string? status)
        {
            var response = new BaseResponse<IPagedResult<TemplateUploadResultDto>>
            {
                Data = await _surveyResultService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new TemplateUploadFilterDto()
                    {
                        SearchKey = searchKey,
                        ReportPeriodId = periodId,
                        Status = status
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary> 
        /// Chi tiết biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        [HttpGet("{id:Guid}/details/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<DCDV03DetailDto>>> GetDetailAsync(
            [FromRoute] Guid id,
            [FromRoute] int page,
            [FromRoute] int pageSize)
        {
            var response = new BaseResponse<IPagedResult<DCDV03DetailDto>>
            {
                Data = await _surveyResultService.GetDetailAsync(
                    new PagingDto(page, pageSize),
                    id),
                IsSuccess = true
            };
            return response;
        }

        /// <summary> 
        /// Chi tiết biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        [HttpGet("{id:Guid}")]
        public async Task<BaseResponse<TemplateUploadDto>> GetAsync(Guid id)
        {
            var response = new BaseResponse<TemplateUploadDto>
            {
                Data = await _surveyResultService.GetAsync(id),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        [HttpPost("import")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.Create)]
        public async Task<BaseResponse<bool>> ImportDataAsync(
            [FromForm][Required] UploadFileDto fileDto,
            [FromForm] Guid? periodId)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _surveyResultService.ImportDataAsync(new UploadReportRequest()
                {
                    Type = TemplateUploadType.DCDV03.ToString(),
                    FileDto = fileDto,
                    PeriodId = periodId
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xác nhận biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("confirm")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ConfirmTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _surveyResultService.ConfirmTemplateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Hủy bỏ biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("cancel")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> CancelTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _surveyResultService.CancelTemplateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Phê duyệt biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("approve")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> ApproveTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _surveyResultService.ApproveTemplateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Từ chối biểu mẫu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("refuse")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.Approve)]
        public async Task<BaseResponse<bool>> RefuseTemplateAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _surveyResultService.RefuseTemplateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải file dữ liệu import Câu hỏi khảo sát
        /// </summary>
        /// <param name="templateType"></param>
        /// <returns></returns>
        [HttpGet("{id:Guid}/export")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportDataAsync([FromRoute] Guid id)
        {
            var fileResult = await _surveyResultService.ExportDataAsync(new EntityDto() { Id = id });
            return AttachmentResult(fileResult);
        }

        /// <summary>
        /// Tải mẫu nhập liệu báo cáo Câu hỏi khảo sát
        /// </summary>
        /// <param name="templateType"></param>
        /// <returns></returns>
        [HttpGet("download")]
        [FeatureAuthorize(FeatureName.DCDV03Report, featureRoles: FeatureRole.View)]
        public async Task<FileResult> ExportTemplateAsync()
        {
            var fileResult = await _surveyResultService.DownloadTemplateAsync();
            return AttachmentResult(fileResult);
        }
    }
}
