using System.Data;
using IERP.Application.Dtos.Common;
using IERP.Common.EntityInterface;

namespace IERP.Application.Interfaces
{
    public interface INumberingService
    {
        public Task<GenerateNumberingDto> GenerateObjectNo<TEntity>(string moduleName, IDbTransaction transaction = null) where TEntity : class, IEntityBase, IDocumentEntity;
    }
}
