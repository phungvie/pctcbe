using System.Linq.Expressions;
using IERP.Common.Constants;
using IERP.Common.EntityInterface;

namespace IERP.Common.EFCore.UnitOfWork
{
    public interface IRepository<TEntity> where TEntity : class, IEntityBase
    {
        #region Refresh

        void RefreshEntity(TEntity entity);

        #endregion

        #region Get
        IQueryable<TEntity> Query(Expression<Func<TEntity, bool>> predicate = null, params Expression<Func<TEntity, object>>[] includeProperties);

        IQueryable<TEntity> Include(params Expression<Func<TEntity, object>>[] includeProperties);

        TEntity GetFirstOrDefault(Expression<Func<TEntity, bool>> predicate);

        Task<TEntity> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);

        Task<TEntity> FindByIdAsync(object id);

        TEntity FindById(object id);

        bool Exist(Expression<Func<TEntity, bool>> predicate);

        Task<bool> ExistAsync(Expression<Func<TEntity, bool>> predicate);

        IQueryable<TEntity> FromSql(string sql, params object[] parameters);

        Task<TEntity> SingleAsync(Expression<Func<TEntity, bool>> predicate);

        int Count(Expression<Func<TEntity, bool>> predicate);

        Task<int> CountAsync();

        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

        public List<TEntity> WhereBulkContains(List<Guid> listWhereInIds, IQueryable<Guid> tempTable, string keyContains, Expression<Func<TEntity, TEntity>>? selector = null, Expression<Func<TEntity, object>>? orderBy = null, bool isTracking = false, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, bool>>? extraCondition = null, params Expression<Func<TEntity, Object>>[] includes);

        public List<TResult> WhereBulkContains<TResult>(List<Guid> listWhereInIds, IQueryable<Guid> tempTable, string keyContains, Expression<Func<TEntity, TResult>>? selector = null, Expression<Func<TEntity, object>>? orderBy = null, bool isTracking = false, int batchRead = CommonConstants.LimitDataReader, Expression<Func<TEntity, bool>>? extraCondition = null, params Expression<Func<TEntity, Object>>[] includes);
        #endregion

        #region Insert
        TEntity Insert(TEntity entity);

        Task<TEntity> InsertAsync(TEntity entity);

        TEntity InsertAndGet(TEntity entity);

        Task<TEntity> InsertAndGetAsync(TEntity entity);

        TEntity InsertOrUpdateAndGet(TEntity entity);

        TEntity InsertOrUpdate(TEntity entity);

        Task<TEntity> InsertOrUpdateAndGetAsync(TEntity entity);

        Task<TEntity> InsertOrUpdateAsync(TEntity entity);
        #endregion

        #region Update
        TEntity Update(TEntity entity);

        Task<TEntity> UpdateAsync(TEntity entity);

        TEntity Update(TEntity entity, params Expression<Func<TEntity, object>>[] changedProperties);
        #endregion

        #region Delete
        void Delete(TEntity entity);

        Task DeleteAsync(TEntity entity);

        void Delete(object id);

        Task DeleteAsync(object id);

        void Delete(Expression<Func<TEntity, bool>> predicate);

        Task DeleteAsync(Expression<Func<TEntity, bool>> predicate);
        #endregion

        #region BulkOperations

        void BulkInsert(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true);

        Task BulkInsertAsync(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true);

        void BulkUpdate(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true);

        Task BulkUpdateAsync(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true);
        #endregion
    }
}
