using System.ComponentModel.DataAnnotations;
using System.Reflection;
using IERP.Common.Dependency;
using IERP.Common.EntityInterface;
using IERP.Common.Enums;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;

namespace IERP.Common.EFCore.Extensions
{
    public static class AuditConceptExtention
    {
        public static void ApplyAuditConcepts<TEntity>(
            this IEnumerable<TEntity> entities,
            ActionType actionType = ActionType.Added,
            Dictionary<string, object>? dicPropertiesToUpdate = null,
            bool isAuditConceptsApply = true)
        {
            var typeOfEntity = typeof(TEntity);
            var keyProps = typeOfEntity.GetProperties().Where(p => p.GetCustomAttribute<KeyAttribute>() != null).ToArray();
            var isGuidKey = false;
            if (keyProps.Count() == 1)
                isGuidKey = keyProps[0].PropertyType == typeof(Guid);

            var userId = ScopeDependency<IApiSession>.Instance.UserId;
            var dateNow = DateTime.UtcNow;

            if (dicPropertiesToUpdate == null)
                dicPropertiesToUpdate = new Dictionary<string, object>();

            switch (actionType)
            {
                case ActionType.Added:
                    dicPropertiesToUpdate.Add(nameof(ISoftDeletableEntity.IsDeleted), false);
                    if (isAuditConceptsApply)
                    {
                        dicPropertiesToUpdate.Add(nameof(ICreatedDateAuditableEntity.CreatedAt), dateNow);
                        dicPropertiesToUpdate.Add(nameof(ICreatedUserAuditableEntity.CreatedBy), userId);
                    }
                    break;
                case ActionType.Modified:
                    if (isAuditConceptsApply)
                    {
                        dicPropertiesToUpdate.Add(nameof(IUpdatedDateAuditableEntity.ModifiedAt), dateNow);
                        dicPropertiesToUpdate.Add(nameof(IUpdatedUserAuditableEntity.ModifiedBy), userId);
                    }
                    break;
            }
            foreach (var entity in entities)
            {
                if (isGuidKey && ((Guid)keyProps[0].GetValue(entity)) == Guid.Empty)
                    entity.As<IEntityBase<Guid>>().Id = SequentialGuid.NewGuid();

                entity.SetProperties(dicPropertiesToUpdate);
            }
        }
    }
}
