using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Application.Services.Implementations.FileHandlers;
using IERP.Common.Dependency;
using IERP.Common.EFCore;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Models.Main;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;

namespace IERP.Application.Services.Implementations.Common
{
    public class FileHandlerServiceFactory : IFileHandlerServiceFactory
    {
        private readonly ILogger<CommonXlsIOFileHandler> _logger;

        public FileHandlerServiceFactory(
            ILogger<CommonXlsIOFileHandler> logger)
        {
            _logger = logger;
        }

        public IXlsIOFileHandler GetService(TemplateUploadType templateType)
        {
            return templateType switch
            {
                TemplateUploadType.KHTC04 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC04XlslOFileHandler>(),
                TemplateUploadType.KHTC05 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC05XlslOFileHandler>(),
                TemplateUploadType.KHTC06 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC06XlslOFileHandler>(),
                TemplateUploadType.KHTC07 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC07XlslOFileHandler>(),
                TemplateUploadType.KHTC07v2 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC07v2XlslOFileHandler>(),
                TemplateUploadType.KHTC08 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC08XlslOFileHandler>(),
                TemplateUploadType.KHTC09 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC09XlslOFileHandler>(),
                TemplateUploadType.KHTC12 => ServiceLocator.ServiceProvider.GetRequiredService<KHTC12XlslOFileHandler>(),
                _ => ServiceLocator.ServiceProvider.GetRequiredService<CommonXlsIOFileHandler>()
            };
        }

        public object GetDynamicRepository<TDbContext>(TemplateUploadType templateType, Type typeOfEntity, IUnitOfWork<TDbContext> _coreUnitOfWork)
            where TDbContext : BaseDbContext
        {
            MethodInfo method = _coreUnitOfWork.GetType().GetMethod("GetRepository");
            MethodInfo generic = method.MakeGenericMethod(typeOfEntity);
            return generic.Invoke(_coreUnitOfWork, new object[] { });
        }

        public Type GetFileItemType(TemplateUploadType templateType)
        {
            return templateType switch
            {
                TemplateUploadType.SA01 => typeof(SA01Detail),
                TemplateUploadType.SA02 => typeof(SA02Detail),
                TemplateUploadType.SA03 => typeof(SA03Detail),
                TemplateUploadType.SA04 => typeof(SA04Detail),
                TemplateUploadType.SA05 => typeof(SA05Detail),

                TemplateUploadType.KT02 => typeof(KT02Detail),
                TemplateUploadType.KT03 => typeof(KT03Detail),
                TemplateUploadType.KT04 => typeof(KT04Detail),
                TemplateUploadType.KT05 => typeof(KT05Detail),
                TemplateUploadType.KT06 => typeof(KT06Detail),
                TemplateUploadType.KT07 => typeof(KT07Detail),
                TemplateUploadType.KT08 => typeof(KT08Detail),
                TemplateUploadType.KT09 => typeof(KT09Detail),

                TemplateUploadType.VH01 => typeof(VH01Detail),
                TemplateUploadType.VH02 => typeof(VH02Detail),
                TemplateUploadType.VH03 => typeof(VH03Detail),
                TemplateUploadType.VH04 => typeof(VH04Detail),
                TemplateUploadType.VH05 => typeof(VH05Detail),
                TemplateUploadType.VH06 => typeof(VH06Detail),

                TemplateUploadType.KHTC04 => typeof(KHTC04Detail),
                TemplateUploadType.KHTC05 => typeof(KHTC05Detail),
                TemplateUploadType.KHTC06 => typeof(KHTC06Detail),
                TemplateUploadType.KHTC07 => typeof(KHTC07Detail),
                TemplateUploadType.KHTC07v2 => typeof(KHTC07CashOutflow),
                TemplateUploadType.KHTC08 => typeof(KHTC08Detail),
                TemplateUploadType.KHTC09 => typeof(KHTC09Detail),
                TemplateUploadType.KHTC10 => typeof(KHTC10Detail),
                TemplateUploadType.KHTC11 => typeof(KHTC11Detail),
                TemplateUploadType.KHTC12 => typeof(KHTC12Detail),

                TemplateUploadType.NS01 => typeof(NS01Detail),
                TemplateUploadType.DCDV03 => typeof(DCDV03Detail),
                TemplateUploadType.Question => typeof(Question),

                TemplateUploadType.CN01 => typeof(CN01Detail),
                TemplateUploadType.CN02 => typeof(CN02Detail),
                TemplateUploadType.CN03 => typeof(CN03Detail),
                TemplateUploadType.CN04 => typeof(CN04Detail),

                TemplateUploadType.HK01 => typeof(HK01Detail),
                TemplateUploadType.HK02 => typeof(HK02Detail),

                TemplateUploadType.KT01 => typeof(KT01Detail),
                TemplateUploadType.AN01 => typeof(AN01Detail),
                TemplateUploadType.AN02 => typeof(AN02Detail),
                TemplateUploadType.AN03 => typeof(AN03Detail),
                TemplateUploadType.CAPEX01 => typeof(CAPEX01Detail),
                TemplateUploadType.CAPEX02 => typeof(CAPEX02Detail),
                TemplateUploadType.CM01 => typeof(CM01Detail),
                TemplateUploadType.TQ01 => typeof(TQ01Detail),

                TemplateUploadType.TTKD01 => typeof(TTKD1Detail),
                TemplateUploadType.TTKD02 => typeof(TTKD2Detail),
                
                TemplateUploadType.TK01 => typeof(TK1Detail),
                TemplateUploadType.TK02 => typeof(TK2Detail),
                TemplateUploadType.HTGH01 => typeof(HTGH1Detail),
                TemplateUploadType.HTGH02 => typeof(HTGH2Detail),
                TemplateUploadType.HTGH03 => typeof(HTGH3Detail),
                TemplateUploadType.UKQKD01 => typeof(UKQKD01Detail),
                TemplateUploadType.UKQKD02 => typeof(UKQKD02Detail),
                TemplateUploadType.UKQKD03 => typeof(UKQKD03Detail),
                TemplateUploadType.UKQKD04 => typeof(UKQKD04Detail),
                TemplateUploadType.UKQKD05 => typeof(UKQKD05Detail),
                TemplateUploadType.UKQKD06 => typeof(UKQKD06Detail),
                TemplateUploadType.UKQKD07 => typeof(UKQKD07Detail),
                TemplateUploadType.UKQKD08 => typeof(UKQKD08Detail),
                TemplateUploadType.KT10 => typeof(KT10Detail),
                _ => throw new NotSupportedException()
            };
        }
    }
}
