using System.Data;
using IERP.Common.EntityInterface;

namespace IERP.Common.EFCore.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        BaseDbContext Context { get; }

        IDbConnection Connection { get; }

        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class, IEntityBase;

        int Complete(bool ensureAutoHistory = false);

        Task<int> CompleteAsync(bool ensureAutoHistory = false);

        Task BulkSaveChangesAsync();

        void BulkSaveChanges();

        int ExecuteSqlCommand(string sql, params object[] parameters);

        IQueryable<TEntity> FromSql<TEntity>(string sql, params object[] parameters) where TEntity : class;
    }
}
