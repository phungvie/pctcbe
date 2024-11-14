using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Models.Common;
using IERP.Services.Implementations;

namespace IERP.Application.Services.Implementations
{
    public class DataWarehouseService : IDataWarehouseService
    {
        private IRepository<DataWarehouse> _datawarehouseRepository => _coreUnitOfWork.GetRepository<DataWarehouse>();
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<QuestionService> _logger;

        public DataWarehouseService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IMapper mapper,
            IMenoryCacheManager menoryCacheManager,
            ILogger<QuestionService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<DataWarehouseDto> GetAsync()
        {
            _logger.LogInformation("Begin: GetAsync");
            var datawarehouse = await _datawarehouseRepository.Query().FirstOrDefaultAsync();
            if (datawarehouse == null)
            {
                throw new BusinessException($"Object not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<DataWarehouseDto>(datawarehouse);
        }

        public async Task<bool> UpdateAsync(DataWarehouseUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var datawarehouse = await _datawarehouseRepository.Query().FirstOrDefaultAsync();
            if (datawarehouse == null)
            {
                throw new BusinessException($"Object not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            datawarehouse = _mapper.Map(dto, datawarehouse);
            await _datawarehouseRepository.UpdateAsync(datawarehouse);
            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }
    }
}

