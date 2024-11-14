using IERP.Application.Dtos.Shared;
using IERP.Core.Entities.Common;

namespace IERP.Application.Interfaces.Internal
{
    public interface IConfigTextManager
    {
        ConfigText[] GetConfigValueFromCache();

        DictionaryItemDto[] GetConfigTextByGroups(string groupNames);

        ConfigText GetConfigValueByGroupAndValue(string groupName, string keyValue);

        Task<bool> UpdateAsync(DictionaryItemDto[] dtos);
    }
}
