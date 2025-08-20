using IERP.Common.EntityInterface;

namespace IERP.Common.EFCore.UnitOfWork
{
    public interface IRepositoryFactory
    {
        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class, IEntityBase;
    }
}
