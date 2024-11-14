using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.VariantTypes;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.External;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Helpers;
using IERP.Common.Models.Common;
using IERP.Common.Models.External;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;
using IERP.Services.Helpers;
using IERP.Services.Implementations;

namespace IERP.Application.Services.Implementations
{
    public class PeriodResourceConfigService : IPeriodDataSourceConfigService
    {
        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        private IRepository<PeriodDataSourceConfig> _reportdsRepository => _coreUnitOfWork.GetRepository<PeriodDataSourceConfig>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<VReportVersion> _reportVersionRepository => _externalUnitOfWork.GetRepository<VReportVersion>();

        public PeriodResourceConfigService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IUnitOfWork<ExternalDbContext> externalUnitOfWork,
            IMapper mapper,
            ILogger<QuestionService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _externalUnitOfWork = externalUnitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<VReportVersionDto[]> GetReportVersionAsync(Guid reportPeriodId)
        {
            //var reportPeriod = await _reportPeriodRepository.Query(x => x.Id == reportPeriodId).FirstOrDefaultAsync();
            //if (reportPeriod == null)
            //    throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            //if (reportPeriod.Type != PeriodType.Month.ToString())
            //    throw new BusinessException($"The ReportPeriod {reportPeriod.Type.ToDictionaryItemDto<PeriodType>().DisplayText} type is not supported!", AppErrorCode.UNSUPPORT_REPORTPERIOD_TYPE);

            //var periodDate = new DateTime(reportPeriod.Year, 1, 1);
            //var toPeriodDate = new DateTime(reportPeriod.Year + 3, 1, 1);
            //var rangOfMonths = DateTimeHelper.MonthOfRanges(periodDate, toPeriodDate);
            var rpVersions = await _reportVersionRepository.Query().ToListAsync();
            return _mapper.Map<VReportVersionDto[]>(rpVersions);
        }

        public async Task<PeriodDataSoureConfigDto[]> GetPeriodDataSourceAsync(Guid reportPeriodId)
        {
            var reportPeriod = await _reportPeriodRepository.Query(x => x.Id == reportPeriodId).FirstOrDefaultAsync();
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reportPeriod.Type != PeriodType.Month.ToString())
                throw new BusinessException($"The ReportPeriod {reportPeriod.Type} is not supported!", AppErrorCode.UNSUPPORT_REPORTPERIOD_TYPE);

            var periodDate = new DateTime(reportPeriod.Year, 1, 1);
            var toPeriodDate = new DateTime(reportPeriod.Year + 3, 1, 1);
            int monthperiod = Convert.ToInt32(reportPeriod.Month);
            var yearOfRanges = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);
            var resultData = new List<PeriodDataSoureConfigDto>();
            var dataOfPeriods = await _reportdsRepository.Query(x => x.ReportPeriodId == reportPeriodId).ToListAsync();
            if( !dataOfPeriods.Any())
            {
               for(int i = monthperiod; i >=1; i--) {
                    var reportMonthPeriod = await _reportPeriodRepository.Query(x => x.Month == i && x.Year == reportPeriod.Year ).FirstOrDefaultAsync();
                    Guid reportMonthPeriodId  = reportMonthPeriod.Id;
                    var dataOfMonthPeriods = await _reportdsRepository.Query(x => x.ReportPeriodId == reportMonthPeriodId).ToListAsync();
                    if (dataOfMonthPeriods.Any())
                    {
                        resultData = _mapper.Map<List<PeriodDataSoureConfigDto>>(dataOfMonthPeriods);
                        var currentYearInList = resultData.Select(x => x.Year).ToList();
                        var missingYears = yearOfRanges.Except(currentYearInList).ToArray();
                        missingYears.ForEach(year =>
                        {
                            resultData.Add(new PeriodDataSoureConfigDto()
                            {
                                Id = Guid.Empty,
                                Year = year
                            });
                        });
                        return resultData.OrderBy(x => x.Year).ToArray();    
                        
                        
                    }                   
               } 
               
            }
            else if (dataOfPeriods.Any())
            {
                resultData = _mapper.Map<List<PeriodDataSoureConfigDto>>(dataOfPeriods);
                var currentYearInList = resultData.Select(x => x.Year).ToList();
                var missingYears = yearOfRanges.Except(currentYearInList).ToArray();
                missingYears.ForEach(year =>
                {
                    resultData.Add(new PeriodDataSoureConfigDto()
                    {
                        Id = Guid.Empty,
                        Year = year
                    });
                });
                return resultData.OrderBy(x => x.Year).ToArray();
            }
            yearOfRanges.ForEach(year =>
            {
                resultData.Add(new PeriodDataSoureConfigDto()
                {
                    Id = Guid.Empty,
                    Year = year
                });
            });
            return resultData.ToArray();
        }

        public async Task<bool> SavePeriodDataSourceAsync(Guid reportPeriodId, PeriodDataSoureConfigDto[] dtos)
        {
            var reportPeriod = await _reportPeriodRepository.Query(x => x.Id == reportPeriodId).FirstOrDefaultAsync();
            if (reportPeriod == null)
                throw new BusinessException($"Object with id = {reportPeriodId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (reportPeriod.Type != PeriodType.Month.ToString())
                throw new BusinessException($"The ReportPeriod {reportPeriod.Type.ToDictionaryItemDto<PeriodType>().DisplayText} type is not supported!", AppErrorCode.UNSUPPORT_REPORTPERIOD_TYPE);

            var oldData = await _reportdsRepository.Query(x => x.ReportPeriodId == reportPeriodId).ToListAsync();
            var oldDataIds = oldData.Select(x => x.Id).ToList();

            var periodDate = new DateTime(reportPeriod.Year, 1, 1);
            var toPeriodDate = new DateTime(reportPeriod.Year + 3, 1, 1);
            var yearOfRanges = DateTimeHelper.YearOfRanges(periodDate, toPeriodDate);
            if (yearOfRanges.Count() != dtos.Count())
                throw new BusinessException($"The input DataSoure data is incorrect!", AppErrorCode.INVALID_DATA_OF_DATASOURCE);

            var currentYearInReq = dtos.Select(x => x.Year).ToArray();
            var missingYears = yearOfRanges.Except(currentYearInReq).ToArray();
            if (missingYears.Any())
                throw new BusinessException($"Year {string.Join(",", missingYears.ToArray())} is missing from the report!", AppErrorCode.DATASOURCE_YEAR_OUTOFRANGE);

            var outOfRange = currentYearInReq.Except(yearOfRanges).ToArray();
            if (outOfRange.Any())
                throw new BusinessException($"Year {string.Join(",", outOfRange.ToArray())} is beyond the scope of the report!", AppErrorCode.DATASOURCE_YEAR_OUTOFRANGE);

            var dataSoures = _mapper.Map<List<PeriodDataSourceConfig>>(dtos);

            var inputIds = dtos.Where(x => x.Id != null && x.Id != Guid.Empty).Select(x => x.Id).ToList();

            var updateList = dataSoures.Where(x => oldDataIds.Contains(x.Id)).ToList();
            var insertList = dataSoures.Where(x => x.Id == Guid.Empty).ToList();
            var deletedList = oldData.Where(x => !inputIds.Contains(x.Id)).ToList();

            var isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    var propertyInclude = new Dictionary<string, object>()
                    {
                        { nameof(PeriodDataSourceConfig.ReportPeriodId), reportPeriod.Id },
                    };
                    await _reportdsRepository.BulkInsertAsync(insertList, propertyInclude);
                    await _reportdsRepository.BulkUpdateAsync(updateList, propertyInclude);
                    await _reportdsRepository.BulkUpdateAsync(deletedList, new Dictionary<string, object>()
                    {
                        { nameof(PeriodDataSourceConfig.IsDeleted), true },
                    });
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: SavePeriodDataSourceAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }
    }
}
