using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.External;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Models.Common;
using IERP.Common.Models.External;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Identity.Entities.Identity;

namespace IERP.Services.Implementations
{
    public class MasterDataService : IMasterDataService
    {
        private readonly IUnitOfWork<AuthDbContext> _authenUnitOfWork;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        private readonly IApiSession _currentUser;

        private readonly IMapper _mapper;

        private readonly ILogger<MasterDataService> _logger;

        private IRepository<Module> _moduleRepository => _authenUnitOfWork.GetRepository<Module>();

        private IRepository<TemplateConfig> _templateConfigRepository => _coreUnitOfWork.GetRepository<TemplateConfig>();

        private IRepository<SystemConfigurationData> _configDataRepository => _coreUnitOfWork.GetRepository<SystemConfigurationData>();

        private IRepository<TypeOfActivityDetail> _typeOfActivityDetailRepository => _coreUnitOfWork.GetRepository<TypeOfActivityDetail>();

        private IRepository<VBPCVersion> _bpcVersionRepository => _externalUnitOfWork.GetRepository<VBPCVersion>();

        private IRepository<VCompany> _vCompanyRepository => _externalUnitOfWork.GetRepository<VCompany>();

        public MasterDataService(
          IUnitOfWork<AuthDbContext> authenUnitOfWork,
          IUnitOfWork<CoreDbContext> coreUnitOfWork,
          IUnitOfWork<ExternalDbContext> externalUnitOfWork,
          IApiSession currentUser,
          IMapper mapper,
          ILogger<MasterDataService> logger)
        {
            _authenUnitOfWork = authenUnitOfWork;
            _coreUnitOfWork = coreUnitOfWork;
            _externalUnitOfWork = externalUnitOfWork;
            _currentUser = currentUser;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ModuleDto[]> GetAllFeatureAsync()
        {
            _logger.LogInformation("Begin: GetAllFeatureAsync");
            var modules = await _moduleRepository.Include(o => o.Features.OrderBy(f => f.SortOrder))
                                                 .OrderBy(x => x.SortOrder)
                                                 .ToArrayAsync();

            _logger.LogInformation("End: GetAllFeatureAsync");
            return _mapper.Map<ModuleDto[]>(modules);
        }

        public async Task<UserGuideInfoDto> GetUserGuideInfoAsync()
        {
            var configKeys = new List<string>()
            {
                ConfigurationDataKey.UserGuide,
                ConfigurationDataKey.LoginGuide
            };
            var configs = await _configDataRepository.Query(x => configKeys.Contains(x.Key)).ToListAsync();
            var config = await _configDataRepository.Query(x => x.Key == ConfigurationDataKey.UserGuide).FirstOrDefaultAsync();
            return new UserGuideInfoDto()
            {
                UserGuideUrl = configs.FirstOrDefault(x => x.Key == ConfigurationDataKey.UserGuide)?.Value ?? string.Empty,
                LoginGuideUrl = configs.FirstOrDefault(x => x.Key == ConfigurationDataKey.LoginGuide)?.Value ?? string.Empty,
            };
        }

        public async Task<bool> UpdateUserGuideInfoAsync(UserGuideInfoDto dto)
        {
            var configKeys = new List<string>()
            {
                ConfigurationDataKey.UserGuide,
                ConfigurationDataKey.LoginGuide
            };
            var configs = await _configDataRepository.Query(x => configKeys.Contains(x.Key)).ToListAsync();
            var isExistUserGuide = configs.Any(x => x.Key == ConfigurationDataKey.UserGuide);
            var isExistLoginGuide = configs.Any(x => x.Key == ConfigurationDataKey.LoginGuide);
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                if (!isExistUserGuide)
                {
                    _configDataRepository.Insert(new SystemConfigurationData()
                    {
                        Key = ConfigurationDataKey.UserGuide,
                        Value = dto.UserGuideUrl,
                        DataType = DataType.String
                    });
                }
                else
                {
                    var userGuideConfig = configs.FirstOrDefault(x => x.Key == ConfigurationDataKey.UserGuide);
                    userGuideConfig.Value = dto.UserGuideUrl;
                    _configDataRepository.Update(userGuideConfig);
                }
                if (!isExistLoginGuide)
                {
                    _configDataRepository.Insert(new SystemConfigurationData()
                    {
                        Key = ConfigurationDataKey.LoginGuide,
                        Value = dto.LoginGuideUrl,
                        DataType = DataType.String
                    });
                }
                else
                {
                    var loginGuideConfig = configs.FirstOrDefault(x => x.Key == ConfigurationDataKey.LoginGuide);
                    loginGuideConfig.Value = dto.LoginGuideUrl;
                    _configDataRepository.Update(loginGuideConfig);
                }
                await _coreUnitOfWork.CompleteAsync(transaction: transaction);
                transaction.Commit();
            }
            return true;
        }

        public async Task<TemplateConfigDto[]> GetAllTemplateConfigAsync()
        {
            var templateConfigs = await _templateConfigRepository.Query().ToArrayAsync();
            return _mapper.Map<TemplateConfigDto[]>(templateConfigs);
        }

        public async Task<VBPCVersionDto[]> GetBPCVersionAsync(int year)
        {
            var versions = await _bpcVersionRepository.Query(x => x.Year == year).ToArrayAsync();
            return _mapper.Map<VBPCVersionDto[]>(versions);
        }

        public async Task<VCompanyDto[]> GetAllVCompaniesAsync()
        {
            var vCompanies = await _vCompanyRepository.Query().OrderBy(x => x.CompanyNo).ToListAsync();
            return _mapper.Map<VCompanyDto[]>(vCompanies);
        }

        public async Task<TypeOfActivityDetailDto[]> GetAllActionDetailAsync()
        {
            var actionDetails = await _typeOfActivityDetailRepository.Query().OrderBy(x => x.SortOrder).ToArrayAsync();
            return _mapper.Map<TypeOfActivityDetailDto[]>(actionDetails);
        }
    }
}
