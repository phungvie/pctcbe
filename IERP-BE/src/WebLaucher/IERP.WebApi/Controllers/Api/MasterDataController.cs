using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.External;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Internal;
using IERP.Application.Services.Implementations;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Services.Implementations;

namespace IERP.WebApi.Controllers.Api
{
    [ApiController]
    [Route("api/masterdata")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class MasterDataController : BaseApiController
    {
        private readonly IMasterDataService _masterDataService;

        private readonly IConfigTextManager _configTextManager;

        public MasterDataController(
            IConfigTextManager configTextManager,
            IMasterDataService masterDataService)
        {
            _configTextManager = configTextManager;
            _masterDataService = masterDataService;
        }

        /// <summary>
        /// Lấy danh sách config text theo group
        /// </summary>
        [HttpGet("config-text/{configGroups}")]
        public async Task<BaseResponse<DictionaryItemDto[]>> GetConfigTextByGroupAsync([FromRoute][Required] string configGroups)
        {
            if (configGroups.IsNullOrEmpty())
            {
                throw new BusinessException("INVALID PARAMETER", AppErrorCode.INVALID_PARAMETER);
            }
            var response = new BaseResponse<DictionaryItemDto[]>
            {
                Data = _configTextManager.GetConfigTextByGroups(configGroups),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách chức năng
        /// </summary>
        [Authorize]
        [HttpGet("feature/get-all")]
        [ServiceFilter(typeof(UserAcitve))]
        public async Task<BaseResponse<ModuleDto[]>> GetAllFeatureAsync()
        {
            var response = new BaseResponse<ModuleDto[]>
            {
                Data = await _masterDataService.GetAllFeatureAsync(),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy đường dẫn hướng dẫn sử dụng
        /// </summary>
        [HttpGet("user-guide")]
        public async Task<BaseResponse<UserGuideInfoDto>> GetUserGuideInfoAsync()
        {
            var response = new BaseResponse<UserGuideInfoDto>
            {
                Data = await _masterDataService.GetUserGuideInfoAsync(),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Update đường dẫn hướng dẫn sử dụng
        /// </summary>
        [Authorize]
        [HttpPut("user-guide")]
        [ServiceFilter(typeof(UserAcitve))]
        [FeatureAuthorize(FeatureName.UserGuide, featureRoles: new object[] { FeatureRole.Create, FeatureRole.Manager })]
        public async Task<BaseResponse<bool>> UpdateUserGuideInfoAsync(UserGuideInfoDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _masterDataService.UpdateUserGuideInfoAsync(dto),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy cấu hình biểu mẫu upload
        /// </summary>
        [Authorize]
        [ServiceFilter(typeof(UserAcitve))]
        [HttpGet("get-template-config")]
        public async Task<BaseResponse<TemplateConfigDto[]>> GetAllTemplateConfigAsync()
        {
            var response = new BaseResponse<TemplateConfigDto[]>
            {
                Data = await _masterDataService.GetAllTemplateConfigAsync(),
                IsSuccess = true
            };
            return response;
        }

        /// <summary>
        /// Lấy danh sách bpc versions theo năm
        /// </summary>
        [Authorize]
        [ServiceFilter(typeof(UserAcitve))]
        [HttpGet("bpc-versions")]
        public async Task<BaseResponse<VBPCVersionDto[]>> GetBPCVersionAsync([FromQuery][Required] int year)
        {
            var response = new BaseResponse<VBPCVersionDto[]>
            {
                Data = await _masterDataService.GetBPCVersionAsync(year),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Lấy danh sách KHTC13 mã công ty
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [ServiceFilter(typeof(UserAcitve))]
        [HttpGet("vcompany/get-all")]
        public async Task<BaseResponse<VCompanyDto[]>> GetAllVCompaniesAsync()
        {
            var response = new BaseResponse<VCompanyDto[]>
            {
                Data = await _masterDataService.GetAllVCompaniesAsync(),
                IsSuccess = true
            };
            return response;
        }


        /// <summary>
        /// Lấy danh sách loại hoạt động chi tiết
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [ServiceFilter(typeof(UserAcitve))]
        [HttpGet("activity-details/get-all")]
        public async Task<BaseResponse<TypeOfActivityDetailDto[]>> GetAllActionDetailAsync()
        {
            var response = new BaseResponse<TypeOfActivityDetailDto[]>
            {
                Data = await _masterDataService.GetAllActionDetailAsync(),
                IsSuccess = true
            };
            return response;
        }
    }
}
