using EFCore.BulkExtensions;
using IERP.Common.EFCore.Extensions;
using IERP.Common.EntityInterface;
using IERP.Common.Enums;

namespace IERP.Common.EFCore.UnitOfWork
{
    public partial class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class, IEntityBase
    {
        #region BulkInsert
        public delegate void SetValueToProperty(string propertyName, object propertyValue);

        public async Task BulkInsertAsync(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true)
        {
            entities.ApplyAuditConcepts(ActionType.Added, propertiesToUpdate, isAuditConceptsApply);
            await Context.BulkInsertAsync(entities);
        }

        public void BulkInsert(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true)
        {
            entities.ApplyAuditConcepts(ActionType.Added, propertiesToUpdate, isAuditConceptsApply);
            Context.BulkInsert(entities);
        }
        #endregion

        #region BulkUpdate
        public void BulkUpdate(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true)
        {
            entities.ApplyAuditConcepts(ActionType.Modified, propertiesToUpdate, isAuditConceptsApply);
            Context.BulkUpdate(entities);
        }

        public async Task BulkUpdateAsync(IList<TEntity> entities, Dictionary<string, object> propertiesToUpdate = null, bool isAuditConceptsApply = true)
        {
            entities.ApplyAuditConcepts(ActionType.Modified, propertiesToUpdate, isAuditConceptsApply);
            await Context.BulkUpdateAsync(entities);
        }
        #endregion
    }
}
