using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;

namespace IERP.Application.Interfaces.Common
{
    public interface IFileHandlerServiceFactory
    {
        IXlsIOFileHandler GetService(TemplateUploadType templateType);

        public Type GetFileItemType(TemplateUploadType templateType);

        object GetDynamicRepository<TDbContext>(TemplateUploadType templateType, Type typeOfEntity, IUnitOfWork<TDbContext> _coreUnitOfWork) where TDbContext : BaseDbContext;
    }
}
