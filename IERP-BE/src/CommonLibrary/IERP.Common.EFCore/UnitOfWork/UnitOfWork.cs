using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Concurrent;
using System.Data;
using IERP.Common.EntityInterface;

namespace IERP.Common.EFCore.UnitOfWork
{
    public class UnitOfWork<TContext> : IRepositoryFactory, IUnitOfWork<TContext> where TContext : BaseDbContext
    {
        private readonly TContext _context;

        private bool disposed;

        private ConcurrentDictionary<Type, object> repositories;

        public BaseDbContext Context => _context;

        public IDbConnection Connection => GetDbConnection();

        public UnitOfWork(TContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public int Complete(bool ensureAutoHistory = false)
        {
            //Todo: Save History
            return _context.SaveChanges();
        }

        public async Task<int> CompleteAsync(bool ensureAutoHistory = false, IDbContextTransaction? transaction = null, params IUnitOfWork[] unitOfWorks)
        {
            if (transaction == null)
            {
                using (var innerTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        var count = 0;
                        foreach (var unitOfWork in unitOfWorks)
                        {
                            var uow = unitOfWork as UnitOfWork<BaseDbContext>;
                            uow.Context.Database.UseTransaction(innerTransaction.GetDbTransaction());
                            count += await uow.CompleteAsync(ensureAutoHistory);
                        }
                        _context.Database.UseTransaction(innerTransaction.GetDbTransaction());
                        count += await CompleteAsync(ensureAutoHistory);
                        await innerTransaction.CommitAsync();

                        return count;
                    }
                    catch (Exception ex)
                    {
                        await innerTransaction.RollbackAsync();
                        throw ex;
                    }
                }
            }
            else
            {
                try
                {
                    var count = 0;
                    foreach (var unitOfWork in unitOfWorks)
                    {
                        var uow = unitOfWork as UnitOfWork<BaseDbContext>;
                        uow.Context.Database.UseTransaction(transaction.GetDbTransaction());
                        count += await uow.CompleteAsync(ensureAutoHistory);
                    }
                    _context.Database.UseTransaction(transaction.GetDbTransaction());
                    count += await CompleteAsync(ensureAutoHistory);
                    return count;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<int> CompleteAsync(bool ensureAutoHistory = false)
        {
            var isCount = await _context.SaveChangesAsync();
            foreach (var entry in _context.ChangeTracker.Entries().ToArray())
            {
                entry.State = EntityState.Detached;
            }
            return isCount;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public int ExecuteSqlCommand(string sql, params object[] parameters) => _context.Database.ExecuteSqlRaw(sql, parameters);

        public IQueryable<TEntity> FromSql<TEntity>(string sql, params object[] parameters) where TEntity : class => _context.Set<TEntity>().FromSqlRaw(sql, parameters);

        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class, IEntityBase
        {
            if (repositories == null)
            {
                repositories = new ConcurrentDictionary<Type, object>();
            }

            var type = typeof(TEntity);
            if (!repositories.ContainsKey(type))
            {
                repositories[type] = new BaseRepository<TEntity>(_context);
            }

            return (IRepository<TEntity>)repositories[type];
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    if (repositories != null)
                    {
                        repositories.Clear();
                    }

                    _context.Dispose();
                }
            }

            disposed = true;
        }

        protected IDbConnection GetDbConnection()
        {
            var connection = _context.Database.GetDbConnection();
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            return connection;
        }

        public async Task BulkSaveChangesAsync(IDbContextTransaction? transaction = null, params IUnitOfWork[] unitOfWorks)
        {
            using (var innerTransaction = (transaction ?? _context.Database.BeginTransaction()))
            {
                try
                {
                    var count = 0;
                    foreach (var unitOfWork in unitOfWorks)
                    {
                        var uow = unitOfWork as UnitOfWork<BaseDbContext>;
                        uow.Context.Database.UseTransaction(innerTransaction.GetDbTransaction());
                        await uow.BulkSaveChangesAsync();
                    }

                    await BulkSaveChangesAsync();
                    innerTransaction.Commit();
                    return;
                }
                catch (Exception ex)
                {
                    innerTransaction.Rollback();
                    throw ex;
                }
            }
        }

        public Task BulkSaveChangesAsync() => _context.BulkSaveChangesAsync();

        public void BulkSaveChanges() => _context.BulkSaveChanges();
    }
}
