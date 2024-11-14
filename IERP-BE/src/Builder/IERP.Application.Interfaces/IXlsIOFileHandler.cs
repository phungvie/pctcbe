using Microsoft.AspNetCore.Http;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Shared;
using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Core.Entities.Common;

namespace IERP.Application.Interfaces
{
    public interface IXlsIOFileHandler
    {
        Task<DataFromFileResDto> GetDataFromXlsxFileAsync(IFormFile xlsxFile, string templateType, Type typeOfEntity, ReportPeriod? reportPeriod = null, Dictionary<string, string>? dicFilterParams = null);

        Task<(string fileName, MemoryStream file)> GetXlsxTemplateFileAsync(string templateType, Type typeOfEntity, Dictionary<string, string>? dicFilterParams = null, ReportPeriod? reportPeriod = null);

        Task<(object ItemData, ColumnViewerDto[] ColumnViewers)> GetTemplateItemAsync<TDbContext>(Guid templateUploadId, string templateType, Type typeOfEntity, IUnitOfWork<TDbContext> unitOfWork, Guid? reportPeriodId = null) where TDbContext : BaseDbContext;
    }
}
