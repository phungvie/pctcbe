using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Respose;
using IERP.Application.Infrastructure.Attributes;
using IERP.Application.Infrastructure.Filters;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.Enums;

namespace IERP.WebApi.Controllers.Api
{
    [Authorize]
    [Route("api/datawarehouse")]
    [ApiController]
    [ServiceFilter(typeof(UserAcitve))]
    public class DataWarehouseController : ControllerBase
    {
        private readonly IDataWarehouseService _datawarehouseService;

        public DataWarehouseController(IDataWarehouseService datawarehouseService)
        {
            _datawarehouseService = datawarehouseService;
        }

        [HttpGet("get")]
        [FeatureAuthorize(FeatureName.DataWarehouse, featureRoles: FeatureRole.View)]
        public async Task<BaseResponse<DataWarehouseDto>> GetAsync()
        {
            var data = await _datawarehouseService.GetAsync();
            var response = new BaseResponse<DataWarehouseDto>
            {
                Data = data,
                IsSuccess = true
            };
            return response;
        }

        [HttpPost("update")]
        [FeatureAuthorize(FeatureName.DataWarehouse, featureRoles: FeatureRole.Manager)]
        public async Task<BaseResponse<bool>> UpdateAsync(DataWarehouseUpdateDto dto)
        {
            var response = new BaseResponse<bool>
            {
                Data = await _datawarehouseService.UpdateAsync(dto),
                IsSuccess = true
            };
            return response;
        }
    }
}
