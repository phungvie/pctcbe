using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.External;

namespace IERP.Application.Interfaces
{
    public interface IMasterDataService
    {
        Task<ModuleDto[]> GetAllFeatureAsync();

        Task<UserGuideInfoDto> GetUserGuideInfoAsync();

        Task<bool> UpdateUserGuideInfoAsync(UserGuideInfoDto dto);

        Task<TemplateConfigDto[]> GetAllTemplateConfigAsync();

        Task<VBPCVersionDto[]> GetBPCVersionAsync(int year);

        Task<VCompanyDto[]> GetAllVCompaniesAsync();

        Task<TypeOfActivityDetailDto[]> GetAllActionDetailAsync();
    }
}
