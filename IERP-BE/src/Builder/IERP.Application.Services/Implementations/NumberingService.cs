using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using IERP.Application.Dtos.Common;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.EntityInterface;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;

namespace IERP.Services.Implementations
{
    public class NumberingService : INumberingService
    {

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentUser;

        private readonly IMapper _mapper;

        private readonly ILogger<NumberingService> _logger;

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        public NumberingService(
          IUnitOfWork<CoreDbContext> coreUnitOfWork,
          IApiSession currentUser,
          IMapper mapper,
          ILogger<NumberingService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentUser = currentUser;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<GenerateNumberingDto> GenerateObjectNo<TEntity>(string moduleName, IDbTransaction transaction = null) where TEntity : class, IEntityBase, IDocumentEntity
        {
            _logger.LogInformation("Begin: GenerateObjectNo");
            var count = 0;
            var numberingRepository = _coreUnitOfWork.GetRepository<ConfigNumbering>();
            var numberingKeywordRepository = _coreUnitOfWork.GetRepository<ConfigNumberingKeyword>();
            var configNumbering = await _numberingRepository.Query(x => x.Type == moduleName).FirstOrDefaultAsync();

            var currentDate = DateTime.Now;
            string newObjectNo = configNumbering.Prefix;
            var startNumber = 0;
            do
            {
                if (!Int32.TryParse(configNumbering.StartNumber, out startNumber))
                    throw new BusinessException("Config generate no wrong", AppErrorCode.WRONG_CONFIG_GENERATE_NO);

                newObjectNo = newObjectNo.Replace(NumberingKeyword.Day, currentDate.Day.ToString().PadLeft(2, '0'));

                newObjectNo = newObjectNo.Replace(NumberingKeyword.Month, currentDate.Month.ToString().PadLeft(2, '0'));

                newObjectNo = newObjectNo.Replace(NumberingKeyword.Year, currentDate.Year.ToString());

                newObjectNo = newObjectNo.Replace(NumberingKeyword.Count, startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0'));

                newObjectNo = newObjectNo.Replace(NumberingKeyword.ShortYear, currentDate.Year.ToString().Remove(0, 2));
                startNumber++;

                count++;
                if (count > CommonConstants.LimitLoop)
                    throw new BusinessException("Can not generate no", AppErrorCode.CAN_NOT_GENERATE_NO);
            }
            while (await IsExistObjectNo<TEntity>(newObjectNo, transaction));

            configNumbering.StartNumber = startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0');

            var generateNumbering = new GenerateNumberingDto();

            generateNumbering.NewObjectNo = newObjectNo;
            generateNumbering.Numbering = _mapper.Map<ConfigNumberingDto>(configNumbering);
            generateNumbering.Type = moduleName;

            _logger.LogInformation("End: GenerateObjectNo");
            return generateNumbering;
        }

        private async Task<bool> IsExistObjectNo<TEntity>(string newObjectNo, IDbTransaction transaction = null) where TEntity : class, IEntityBase, IDocumentEntity
        {
            _logger.LogInformation("Begin: IsExistObjectNo");
            var tempRepository = _coreUnitOfWork.GetRepository<TEntity>();

            _logger.LogInformation("End: IsExistObjectNo");
            return await tempRepository.CountAsync(o => o.No == newObjectNo) > 0;
        }
    }
}
