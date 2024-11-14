using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using IERP.Common.EntityInterface;
using IERP.Common.Extensions;
using IERP.Common.Runtime.Session;

namespace IERP.Common.EFCore.DbAudits
{
    public class DbAuditHelper : IDbAuditHelper
    {
        private readonly IApiSession _currentSession;

        public DbAuditHelper(IApiSession currentSession)
        {
            _currentSession = currentSession;
        }

        public void ApplyAuditConcepts(EntityEntry entry, DateTime dateTimeNow)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    ApplyConceptsForAddedEntity(entry, dateTimeNow);
                    break;
                case EntityState.Modified:
                    ApplyConceptsForModifiedEntity(entry, dateTimeNow);
                    break;
                case EntityState.Deleted:
                    ApplyConceptsForDeletedEntity(entry);
                    break;
            }
        }

        private void ApplyConceptsForAddedEntity(EntityEntry entry, DateTime dateTimeNow)
        {
            SetCreationStatusForStatusProperty(entry);
            SetCreationAuditProperties(entry.Entity, dateTimeNow);
        }

        private static void SetCreationStatusForStatusProperty(EntityEntry entry)
        {
            if (entry.Entity is ISoftDeletableEntity)
            {
                entry.Entity.As<ISoftDeletableEntity>().IsDeleted = false;
            }
        }

        private void SetCreationAuditProperties(object entityAsObj, DateTime dateTimeNow)
        {
            if (entityAsObj is ICreatedDateAuditableEntity)
            {
                entityAsObj.As<ICreatedDateAuditableEntity>().CreatedAt = dateTimeNow;
            }

            if (entityAsObj is ICreatedUserAuditableEntity && !entityAsObj.As<ICreatedUserAuditableEntity>().CreatedBy.HasValue)
            {
                entityAsObj.As<ICreatedUserAuditableEntity>().CreatedBy = _currentSession.UserId;
            }
        }

        private void ApplyConceptsForModifiedEntity(EntityEntry entry, DateTime dateTimeNow)
        {
            SetModificationAuditProperties(entry.Entity, dateTimeNow);
        }

        private void SetModificationAuditProperties(object entityAsObj, DateTime dateTimeNow)
        {
            if (entityAsObj is IUpdatedDateAuditableEntity)
            {
                entityAsObj.As<IUpdatedDateAuditableEntity>().ModifiedAt = dateTimeNow;
            }

            if (entityAsObj is IUpdatedUserAuditableEntity)
            {
                entityAsObj.As<IUpdatedUserAuditableEntity>().ModifiedBy = _currentSession.UserId;
            }
        }

        private void ApplyConceptsForDeletedEntity(EntityEntry entry)
        {
            CancelDeletionForSoftDelete(entry);
        }

        private void CancelDeletionForSoftDelete(EntityEntry entry)
        {
            if (!(entry.Entity is ISoftDeletableEntity))
            {
                return;
            }
            entry.Reload();
            entry.State = EntityState.Modified;
            entry.Entity.As<ISoftDeletableEntity>().IsDeleted = true;
        }
    }
}
