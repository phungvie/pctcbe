using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Interfaces;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Application.Infrastructure.Filters;
using Microsoft.AspNetCore.Authorization;
using Humanizer;
using DocumentFormat.OpenXml.Wordprocessing;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/config-process-data")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ConfigProcessDataController : BaseApiController
    {
        private readonly IConfigProcessDataService _configProcessDataService;

        public ConfigProcessDataController(IConfigProcessDataService configProcessDataService)
        {
            _configProcessDataService = configProcessDataService;
        }

        /// <summary>
        /// Lấy danh sách cấu hình xử lý dữ liệu
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("filter/{page:int}/{pageSize:int}")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<IPagedResult<ConfigProcessDataResultDto>>> FilterAsync(
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<ConfigProcessDataResultDto>>
            {
                Data = await _configProcessDataService.FilterAsync(
                    new PagingDto(page, pageSize),
                    new ConfigProcessDataFilterDto()
                    {
                        SearchKey = searchKey
                    }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chi tiết cấu hình xử lý dữ liệu
        /// </summary>
        [HttpGet("{id:Guid}")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<ConfigProcessDataDto>> GetAsync([FromRoute] Guid id)
        {
            var response = new BaseResponse<ConfigProcessDataDto>
            {
                Data = await _configProcessDataService.GetAsync(id),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Tạo mới cấu hình xử lý dữ liệu
        /// </summary>
        [HttpPost("create")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: new object[] { FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<bool>> CreateAsync(ConfigProcessDataCreateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _configProcessDataService.CreateAsync(dto),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Cập nhật cấu hình xử lý dữ liệu
        /// </summary>
        [HttpPut("update")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: new object[] { FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<bool>> UpdateAsync(ConfigProcessDataUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _configProcessDataService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Xóa cấu hình xử lý dữ liệu
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpDelete("delete")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> DeleteAsync(EntityDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _configProcessDataService.DeleteAsync(new EntityDto()
                {
                    Id = dto.Id,
                }),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh chức năng xử lý dữ liệu được phân quyền
        /// </summary>
        /// <returns></returns>
        [HttpGet("authorized/actions")]
        [FeatureAuthorize(FeatureName.ConfigProcessData, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<ProcessActionResultDto[]>> GetListActionAsync()
        {
            var response = new BaseResponse<ProcessActionResultDto[]>
            {
                Data = await _configProcessDataService.GetListActionAsync(),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Chạy SP xử lý dữ liệu
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("authorized/action/{id:Guid}/execute")]
        public async Task<BaseResponse<SPParamExecuteResDto>> ExecuteAsync(Guid id, ConfigProcessDataSPParamExecuteDto[] dtos)
        {
            var response = new BaseResponse<SPParamExecuteResDto>
            {
                Data = await _configProcessDataService.ExecuteAsync(id, dtos),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy lịch sử chạy SP xử lý dữ liệu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchKey"></param>
        /// <returns></returns>
        [HttpGet("authorized/action/{id:Guid}/histories/{page:int}/{pageSize:int}")]
        public async Task<BaseResponse<IPagedResult<ExecuteSPHistoryDto>>> GetHistoryAsync(
            [FromRoute] Guid id,
            [FromRoute] int page,
            [FromRoute] int pageSize,
            [FromQuery] string? searchKey)
        {
            var response = new BaseResponse<IPagedResult<ExecuteSPHistoryDto>>
            {
                Data = await _configProcessDataService.GetHistoryAsync(
                   new PagingDto(page, pageSize),
                   new ExecuteSPHistoryFilterDto()
                   {
                       ConfigProcessDataId = id,
                       SearchKey = searchKey
                   }),
                IsSuccess = true
            };
            return response;
        }
    }
}
