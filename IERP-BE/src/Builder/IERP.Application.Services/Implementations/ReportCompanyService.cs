using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.External;
using AutoMapper;
using Microsoft.Extensions.Logging;
using IERP.Application.Interfaces.Common;
using IERP.Application.Services.Implementations.FileHandlers;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Runtime.Session;
using IERP.Services.Implementations;
using IERP.Core.Entities.Common;
using IERP.Common.Models.External;
using Microsoft.EntityFrameworkCore;
using IERP.Common.Models.Main;
using IERP.Common.Extensions;
using Humanizer;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using DocumentFormat.OpenXml.Office2010.Excel;
using IERP.Common.Models.Common;
using DocumentFormat.OpenXml.ExtendedProperties;
using System.Reflection.Emit;

namespace IERP.Application.Services.Implementations
{
    public class ReportCompanyService : IReportCompanyService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ILogger<ReportCompanyService> _logger;

        private IRepository<VCompany> _vCompanyRepository => _externalUnitOfWork.GetRepository<VCompany>();

        private IRepository<ReportCompany> _reportCompanyRepository => _coreUnitOfWork.GetRepository<ReportCompany>();

        public ReportCompanyService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IUnitOfWork<ExternalDbContext> externalUnitOfWork,
            IApiSession currentSession,
            ILogger<ReportCompanyService> logger,
            IMapper mapper)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _externalUnitOfWork = externalUnitOfWork;
            _mapper = mapper;
            _currentSession = currentSession;
            _logger = logger;
        }

        public async Task<IPagedResult<ReportCompanyDto>> FilterAsync(PagingDto paging, ReportCompanyFilterDto filterdto)
        {
            var query = _reportCompanyRepository.Query();
            if (!filterdto.SearchKey.IsNullOrEmpty())
                query = query.SearchByFields(filterdto.SearchKey, x => x.CompanyNo);

            var total = await query.CountAsync();
            var reportPeriods = await query.OrderBy(x => x.CompanyNo)
                                           .PageBy(paging.PageNumber * paging.PageSize, paging.PageSize)
                                           .ToArrayAsync();

            var result = new PagedResult<ReportCompanyDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<ReportCompanyDto[]>(reportPeriods),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<ReportCompanyDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _reportCompanyRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<ReportCompanyDto>(rating);
        }

        public async Task<bool> CreateAsync(ReportCompanyCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var isExists = await _reportCompanyRepository.Query(x => x.CompanyNo == dto.CompanyNo)
                                                         .AnyAsync();
            if (isExists)
                throw new BusinessException($"CompanyNo {dto.CompanyNo} already exists in the system!", AppErrorCode.VCOMPANY_ALREADY_EXISTS, new string[] { dto.CompanyNo });

            var reportCompany = _mapper.Map<ReportCompany>(dto);
            await _reportCompanyRepository.InsertAsync(reportCompany);
            _logger.LogInformation("End: CreateAsync");
            return await _coreUnitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var reportCompany = await _reportCompanyRepository.FindByIdAsync(dto.Id);
            if (reportCompany == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            await _reportCompanyRepository.DeleteAsync(reportCompany);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> UpdateAsync(ReportCompanyUpdateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var reportCompany = await _reportCompanyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (reportCompany == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var isExists = await _reportCompanyRepository.Query(x => x.Id != reportCompany.Id && x.CompanyNo == dto.CompanyNo)
                                                         .AnyAsync();
            if (isExists)
                throw new BusinessException($"CompanyNo {dto.CompanyNo} already exists in the system!", AppErrorCode.VCOMPANY_ALREADY_EXISTS, new string[] { dto.CompanyNo });

            reportCompany = _mapper.Map(dto, reportCompany);
            await _reportCompanyRepository.UpdateAsync(reportCompany);
            _logger.LogInformation("End: CreateAsync");
            return await _coreUnitOfWork.CompleteAsync() > 0;
        }

        public async Task<VCompanyDto[]> GetAllVCompaniesAsync()
        {
            var vCompanies = await _vCompanyRepository.Query().OrderBy(x => x.CompanyNo).ToListAsync();
            return _mapper.Map<VCompanyDto[]>(vCompanies);
        }
    }
}
