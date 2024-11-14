using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Shared;
using IERP.Core.Entities.Common;
using IERP.Identity.Entities.Identity;

namespace IERP.Application.Interfaces.Common
{
    public interface IMenoryCacheManager
    {
        List<XlsxReaderConfig> GetXlsxReaderConfigs();

        List<XlsxWriterConfig> GetXlsxWriterConfigs();

        List<ConfigText> GetConfigTexts();

        List<Feature> GetFeatures();

        List<UserGroupFeature> GetGroupFeatures();

        List<UserFeatureRole> GetFeatureRoles();

        string GetFeatureDescription(string featureName);

        DictionaryItemDto? GetDictionaryItemDto(string groupName, string keyValue);

        void DeleteCache(string cacheKeyName);

        List<XlsxWriterSPParam> GetParamsConfig(Guid configId);
    }
}
