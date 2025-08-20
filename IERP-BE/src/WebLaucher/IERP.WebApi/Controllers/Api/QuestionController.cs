using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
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

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/question")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class QuestionController : BaseApiController
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        /// <summary>
        /// Lấy danh sách câu hỏi khảo sát
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<QuestionDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey,
            [FromQuery] bool? isActive)
        {
            var response = new BaseResponse<IPagedResult<QuestionDto>>
            {
                Data = await _questionService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new QuestionFilterDto()
                    {
                        SearchKey = searchKey,
                        IsActive = isActive
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết thông tin câu hỏi khảo sát
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<QuestionDto>> GetAsync(Guid id)
        {
            var data = await _questionService.GetAsync(id);
            var response = new BaseResponse<QuestionDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Cập nhật câu hỏi khảo sát
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(QuestionUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _questionService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Áp dụng/Không áp dụng câu hỏi khảo sát
        /// </summary>
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Manager)]
        [HttpPut("change-activity")]
        public async Task<BaseResponse<bool>> ChangeActivityAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _questionService.ChangeActivityAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Áp dụng/Không áp dụng câu hỏi khảo sát
        /// </summary>
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Manager)]
        [HttpPut("change-order")]
        public async Task<BaseResponse<bool>> ChangeSortOrderAsync(QuestionUpdateOrderDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _questionService.ChangeSortOrderAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Áp dụng/Không áp dụng câu hỏi khảo sát
        /// </summary>
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Manager)]
        [HttpPut("swap-order")]
        public async Task<BaseResponse<bool>> SwapOrderAsync(QuestionSwapOrderDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _questionService.SwapOrderAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Import câu hỏi
        /// </summary>
        [HttpPost("import")]
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Other)]
        public async Task<BaseResponse<bool>> ImportAsync([FromForm][Required] UploadFileDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _questionService.ImportAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tải mẫu import câu hỏi
        /// </summary>
        [HttpPost("download")]
        [FeatureAuthorize(FeatureName.QTDA02SurveyQuestion, featureRoles: FeatureRole.Other)]
        public async Task<FileResult> DownloadTemplateAsync()
        {
            var fileResult = await _questionService.DownloadTemplateAsync();
            return AttachmentResult(fileResult);
        }
    }
}
