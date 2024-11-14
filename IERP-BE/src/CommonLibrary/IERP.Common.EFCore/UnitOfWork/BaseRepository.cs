using Hrm.Common.Extensions;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;
using IERP.Common.Constants;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;

namespace IERP.Common.EFCore.UnitOfWork
{
    public partial class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class, IEntityBase
    {
        public DbContext Context;

        public virtual DbSet<TEntity> Table => Context.Set<TEntity>();

        public BaseRepository(DbContext context)
        {
            Context = context;
        }

        private readonly IApiSession _currentSession;

        #region Refresh

        public void RefreshEntity(TEntity entity)
        {
            Context.Entry(entity).Reload();
        }

        #endregion

        #region Get
        public IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> predicate = null, params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var query = Table.AsNoTracking();
            includeProperties = includeProperties?.Distinct().ToArray();
            if (includeProperties?.Any() == true)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }
            return predicate == null ? query : query.Where(predicate);
        }

        public TEntity GetFirstOrDefault(Expression<Func<TEntity, bool>> predicate)
        {
            return Query(predicate).FirstOrDefault();
        }

        public async Task<TEntity> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Query(predicate).FirstOrDefaultAsync();
        }

        public IQueryable<TEntity> Include(params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var query = Table.AsNoTracking();
            if (includeProperties?.Any() == true)
            {
                foreach (var includeProperty in includeProperties)
                {
                    query = query.Include(includeProperty);
                }
            }
            return query;
        }

        public bool Exist(Expression<Func<TEntity, bool>> predicate)
        {
            return Query().Any(predicate);
        }

        public async Task<bool> ExistAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Query().AnyAsync(predicate);
        }

        public TEntity FindById(object id)
        {
            var typeOfEntity = typeof(TEntity);
            var query = Table.AsNoTracking();
            var keyProps = typeOfEntity.GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() != null).ToArray();
            if (keyProps.Count() != 1)
            {
                throw new NotImplementedException();
            }
            return query.Filter(keyProps[0].Name, id).FirstOrDefault();
        }

        public async Task<TEntity> FindByIdAsync(object id)
        {
            var typeOfEntity = typeof(TEntity);
            var query = Table.AsNoTracking();
            var keyProps = typeOfEntity.GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() != null).ToArray();
            if (keyProps.Count() != 1)
            {
                throw new NotImplementedException();
            }
            return await query.Filter(keyProps[0].Name, id).FirstOrDefaultAsync();
        }

        public IQueryable<TEntity> FromSql(string sql, params object[] parameters) => Table.FromSqlRaw(sql, parameters);

        public async Task<TEntity> SingleAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Query().SingleAsync(predicate);
        }

        public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Query().FirstOrDefaultAsync(predicate);
        }

        public async Task<int> CountAsync()
        {
            return await Query().CountAsync();
        }

        public int Count(Expression<Func<TEntity, bool>> predicate)
        {
            return Query().Where(predicate).Count();
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await Query().Where(predicate).CountAsync();
        }
        #endregion

        #region Insert
        public TEntity Insert(TEntity entity)
        {
            return Table.Add(entity).Entity;
        }

        public Task<TEntity> InsertAsync(TEntity entity)
        {
            return Task.FromResult(Insert(entity));
        }

        public TEntity InsertAndGet(TEntity entity)
        {
            entity = Insert(entity);

            Context.SaveChanges();

            return entity;
        }

        public async Task<TEntity> InsertAndGetAsync(TEntity entity)
        {
            entity = await InsertAsync(entity);

            await Context.SaveChangesAsync();

            return entity;
        }

        public TEntity InsertOrUpdateAndGet(TEntity entity)
        {
            entity = InsertOrUpdate(entity);

            Context.SaveChanges();

            return entity;
        }

        public virtual TEntity InsertOrUpdate(TEntity entity)
        {
            return IsTransient(entity)
                ? Insert(entity)
                : Update(entity);
        }

        public async Task<TEntity> InsertOrUpdateAndGetAsync(TEntity entity)
        {
            entity = await InsertOrUpdateAsync(entity);

            await Context.SaveChangesAsync();

            return entity;
        }

        public async Task<TEntity> InsertOrUpdateAsync(TEntity entity)
        {
            return IsTransient(entity)
                ? await InsertAsync(entity)
                : await UpdateAsync(entity);
        }
        #endregion

        #region Update
        public TEntity Update(TEntity entity)
        {
            Context.Entry(entity).State = EntityState.Modified;
            return entity;
        }

        public Task<TEntity> UpdateAsync(TEntity entity)
        {
            return Task.FromResult(Update(entity));
        }

        protected void TryAttach(TEntity entity)
        {
            try
            {
                if (Context.Entry(entity).State == EntityState.Detached)
                {
                    Table.Attach(entity);
                }
            }
            catch
            {
                // ignored
            }
        }

        public TEntity Update(TEntity entity, params Expression<Func<TEntity, object>>[] changedProperties)
        {
            TryAttach(entity);

            changedProperties = changedProperties?.Distinct().ToArray();

            if (changedProperties?.Any() == true)
            {
                foreach (var property in changedProperties)
                {
                    Context.Entry(entity).Property(property).IsModified = true;
                }
            }
            else
            {
                Context.Entry(entity).State = EntityState.Modified;
            }
            return entity;
        }

        public void UpdateRange(IList<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                Context.Entry(entity).State = EntityState.Modified;
            }
        }

        public async Task UpdateRangeAsync(IList<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                Context.Entry(entity).State = EntityState.Modified;
            }
        }

        #endregion

        #region Delete
        public void Delete(TEntity entity)
        {
            Table.Remove(entity);
        }

        public void Delete(object id)
        {
            var entity = GetFromChangeTrackerOrNull(id);
            if (entity != null)
            {
                Delete(entity);
                return;
            }
            entity = FindById(id);
            if (entity != null)
            {
                Delete(entity);
            }
        }

        public virtual Task DeleteAsync(TEntity entity)
        {
            Delete(entity);
            return Task.FromResult(0);
        }

        public virtual Task DeleteAsync(object id)
        {
            Delete(id);
            return Task.FromResult(0);
        }

        public void Delete(Expression<Func<TEntity, bool>> predicate)
        {
            foreach (var entity in Query().Where(predicate).ToList())
            {
                Delete(entity);
            }
        }

        public Task DeleteAsync(Expression<Func<TEntity, bool>> predicate)
        {
            Delete(predicate);
            return Task.FromResult(0);
        }
        #endregion

        private TEntity GetFromChangeTrackerOrNull(object id)
        {
            //var entry = Context.ChangeTracker.Entries()
            //    .FirstOrDefault(
            //        ent =>
            //            ent.Entity is TEntity &&
            //            EqualityComparer<int>.Default.Equals(id, ((TEntity)ent.Entity).Id)
            //    );

            return null; //entry?.Entity as TEntity;
        }

        private bool IsTransient(IEntityBase entity)
        {
            var typeOfEntity = typeof(TEntity);
            var keyProps = typeOfEntity.GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() != null).ToArray();
            if (keyProps.Count() != 1)
            {
                throw new NotImplementedException();
            }
            return keyProps[0].GetValue(entity) != default;
        }
        public List<TEntity> WhereBulkContains(List<Guid> listWhereInIds, IQueryable<Guid> tempTable, string keyContains, Expression<Func<TEntity, TEntity>>? selector = null, Expression<Func<TEntity, object>>? orderBy = null, bool isTracking = false, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, bool>>? extraCondition = null, params Expression<Func<TEntity, Object>>[] includes)
        {
            var result = new List<TEntity>();
            if (listWhereInIds.IsNullOrEmpty())
                return result;

            var query = isTracking ? Context.Set<TEntity>() : Context.Set<TEntity>().AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            var useTempTable = listWhereInIds.Count > CommonConstants.MinimumIdsForCreateTempTable;
            var collectionIds = useTempTable ? tempTable : listWhereInIds.AsEnumerable();

            query = query.Where(p => collectionIds.Contains(EF.Property<Guid>(p, keyContains)));

            if (extraCondition != null)
            {
                query = query.Where(extraCondition);
            }
            if (useTempTable)
            {
                Context.CreateObjectIdTempTable($"#{nameof(TempIdQueryData)}", listWhereInIds);
            }

            var count = query.Count();

            if (orderBy != null)
            {
                query = query.OrderBy(orderBy);
            }
            else if (count > batchRead)
            {
                query = query.OrderBy(p => EF.Property<object>(p, "Id"));
            }

            if (selector != null)
            {
                query = query.Select(selector);
            }

            var pageSize = batchRead;
            var totalPage = Math.Ceiling((decimal)count / pageSize);
            for (int page = 0; page < totalPage; page++)
            {
                var items = query.Skip(page * pageSize).Take(pageSize).ToList();
                result.AddRange(items);
            }
            if (useTempTable)
            {
                Context.DeleteTempTable($"#{nameof(TempIdQueryData)}");
            }
            return result;
        }

        public List<TResult> WhereBulkContains<TResult>(List<Guid> listWhereInIds, IQueryable<Guid> tempTable, string keyContains, Expression<Func<TEntity, TResult>>? selector = null, Expression<Func<TEntity, object>>? orderBy = null, bool isTracking = false, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, bool>>? extraCondition = null, params Expression<Func<TEntity, Object>>[] includes)
        {
            if (listWhereInIds.IsNullOrEmpty())
                return new List<TResult>();

            var query = isTracking ? Context.Set<TEntity>() : Context.Set<TEntity>().AsNoTracking();

            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            var useTempTable = listWhereInIds.Count > CommonConstants.MinimumIdsForCreateTempTable;
            var collectionIds = useTempTable ? tempTable : listWhereInIds.AsEnumerable();

            query = query.Where(p => collectionIds.Contains(EF.Property<Guid>(p, keyContains)));

            if (extraCondition != null)
            {
                query = query.Where(extraCondition);
            }
            if (useTempTable)
            {
                Context.CreateObjectIdTempTable($"#{nameof(TempIdQueryData)}", listWhereInIds);
            }

            var count = query.Count();

            if (orderBy != null)
            {
                query = query.OrderBy(orderBy);
            }
            else if (count > batchRead)
            {
                query = query.OrderBy(p => EF.Property<object>(p, "Id"));
            }

            var results = new List<TResult>();
            var pageSize = batchRead;
            var totalPage = Math.Ceiling((decimal)count / pageSize);

            if (selector != null)
            {
                for (int page = 0; page < totalPage; page++)
                {
                    var items = query.Skip(page * pageSize).Take(pageSize).Select(selector).ToList();
                    results.AddRange(items);
                }
            }
            else
            {
                for (int page = 0; page < totalPage; page++)
                {
                    var items = query.Skip(page * pageSize).Take(pageSize).Cast<TResult>().ToList();
                    results.AddRange(items);
                }
            }
            if (useTempTable)
            {
                Context.DeleteTempTable($"#{nameof(TempIdQueryData)}");
            }
            return results;
        }
    }
}
