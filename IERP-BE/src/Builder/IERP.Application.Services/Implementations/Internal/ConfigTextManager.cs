using IERP.Application.Dtos.Shared;
using IERP.Application.Interfaces.Common;
using IERP.Application.Interfaces.Internal;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Core.Entities.Common;

namespace IERP.Services.Implementations.Internal
{
    public class ConfigTextManager : IConfigTextManager
    {
        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private IRepository<ConfigText> _configValueRepository => _coreUnitOfWork.GetRepository<ConfigText>();

        public ConfigTextManager(
            IMenoryCacheManager menoryCacheManager,
            IUnitOfWork<CoreDbContext> coreUnitOfWork)
        {
            _menoryCacheManager = menoryCacheManager;
            _coreUnitOfWork = coreUnitOfWork;
        }

        public DictionaryItemDto[] GetConfigTextByGroups(string groupNames)
        {
            List<string> groups = groupNames.Split(",").ToList();
            var configList = _menoryCacheManager.GetConfigTexts().Where(x => groups.Contains(x.ConfigGroup));
            return configList.Select(cfg => new DictionaryItemDto()
            {
                Group = cfg.ConfigGroup,
                Key = cfg.ConfigKey,
                Value = cfg.ConfigValue,
                DisplayText = cfg.DisplayText,
                Order = cfg.ConfigOrder
            }).OrderBy(o => o.Group)
            .ThenBy(o => o.Order).ToArray();
        }

        public ConfigText GetConfigValueByGroupAndValue(string groupName, string value)
            => _menoryCacheManager.GetConfigTexts().FirstOrDefault(o => o.ConfigGroup == groupName && o.ConfigValue == value);

        public async Task<bool> UpdateAsync(DictionaryItemDto[] dtos)
        {
            var keyPair = dtos.Select(o => o.Key).ToList();
            var configList = _menoryCacheManager.GetConfigTexts();
            var updateList = _configValueRepository.Query(o => keyPair.Contains(o.ConfigKey)).ToArray();
            DictionaryItemDto itemDto = new DictionaryItemDto();
            updateList.All(o =>
            {
                itemDto = dtos.Where(dto => dto.Key == o.ConfigKey).FirstOrDefault();
                o.ConfigValue = itemDto.Value;
                o.DisplayText = itemDto.DisplayText;
                return true;
            });
            updateList.Where(o => keyPair.Contains(o.ConfigKey)).All(o =>
            {
                itemDto = dtos.Where(dto => dto.Key == o.ConfigKey).FirstOrDefault();
                o.ConfigValue = itemDto.Value;
                o.DisplayText = itemDto.DisplayText;
                return true;
            });
            if (updateList?.Any() ?? false)
            {
                _configValueRepository.BulkInsert(updateList);
                await _coreUnitOfWork.CompleteAsync();
                _menoryCacheManager.DeleteCache(MemoryCachingKey.CONFIGTEXTS);
            }
            return true;
        }

        public ConfigText[] GetConfigValueFromCache() => _menoryCacheManager.GetConfigTexts().ToArray();
    }
}
