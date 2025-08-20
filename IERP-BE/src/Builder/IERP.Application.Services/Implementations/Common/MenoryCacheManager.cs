using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.Caching;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Libraries.MemoryCache;
using IERP.Core.Entities.Common;
using IERP.Identity.Entities.Identity;

namespace IERP.Services.Implementations.Common
{
    public class MenoryCacheManager : IMenoryCacheManager
    {

        private readonly IServiceScopeFactory _serviceScopeFactory;

        public MenoryCacheManager(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public void DeleteCache(string cacheKeyName)
        {
            MemoryCaching.Instance.Remove(cacheKeyName);
        }

        public List<ConfigText> GetConfigTexts()
        {
            var configTexts = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.CONFIGTEXTS, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<CoreDbContext>>();
                return unitOfWork.GetRepository<ConfigText>().Query().ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return configTexts;
        }

        public DictionaryItemDto? GetDictionaryItemDto(string groupName, string keyValue)
        {
            var config = GetConfigTexts().Where(x => x.ConfigGroup == groupName && x.ConfigValue == keyValue).Select(configText => new DictionaryItemDto
            {
                Group = configText?.ConfigGroup,
                Key = configText?.ConfigKey ?? keyValue,
                Value = keyValue,
                DisplayText = configText?.DisplayText ?? keyValue,
                Order = configText?.ConfigOrder
            })?.FirstOrDefault();

            return config != null ? config : new DictionaryItemDto
            {
                Group = groupName,
                Key = keyValue,
                Value = keyValue,
                DisplayText = keyValue,
                Order = 0
            };
        }

        public List<UserGroupFeature> GetGroupFeatures()
        {
            var userGroupFeatures = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.USERGROUP_FEATURES, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<AuthDbContext>>();
                return unitOfWork.GetRepository<UserGroupFeature>().Query().ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return userGroupFeatures;
        }

        public List<UserFeatureRole> GetFeatureRoles()
        {
            var featureRoles = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.FEATURE_ROLES, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<AuthDbContext>>();
                return unitOfWork.Connection.Query<UserFeatureRole>(StoredProcedureName.GETALL_USER_FEATURE_ROLE, commandType: System.Data.CommandType.StoredProcedure)
                                            .ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return featureRoles;
        }

        public string GetFeatureDescription(string featureName)
        {
            var feature = GetFeatures().FirstOrDefault(x => x.Name == featureName);
            return feature?.Description ?? string.Empty;
        }

        public List<Feature> GetFeatures()
        {
            var features = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.FEATURES, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<AuthDbContext>>();
                return unitOfWork.GetRepository<Feature>().Query().ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return features;
        }

        public List<XlsxReaderConfig> GetXlsxReaderConfigs()
        {
            var readerConfigs = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.XLSX_READER_CONFIGS, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<CoreDbContext>>();
                return unitOfWork.GetRepository<XlsxReaderConfig>()
                                 .Query()
                                 .Include(x => x.XlsxReaderColumns)
                                 .Include(x => x.XlsxReaderSetProperties)
                                 .ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return readerConfigs;
        }

        public List<XlsxWriterConfig> GetXlsxWriterConfigs()
        {
            var readerConfigs = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.XLSX_WRITER_CONFIGS, () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<CoreDbContext>>();
                return unitOfWork.GetRepository<XlsxWriterConfig>()
                                 .Query()
                                 .Include(x => x.XlsxWriterColumns)
                                 .Include(x => x.XlsxWriterSPParams)
                                 .ToList();
            }, new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return readerConfigs;
        }

        public List<XlsxWriterSPParam> GetParamsConfig(Guid configId)
        {
            var configParams = MemoryCaching.Instance.AddOrGetExisting(MemoryCachingKey.XLSX_WRITER_SPPARAM,
            () =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork<CoreDbContext>>();
                return unitOfWork.GetRepository<XlsxWriterSPParam>()
                                 .Query(c => c.Id == configId)
                                 .OrderBy(c => c.SortOrder)
                                 .ToList();
            },
            new CacheItemPolicy() { SlidingExpiration = TimeSpan.FromMinutes(CommonConstants.DefaultCachingExpiration) });
            return configParams;
        }

    }
}
