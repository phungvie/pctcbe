using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace IERP.Common.EFCore.DbAudits
{
    public interface IDbAuditHelper
    {
        void ApplyAuditConcepts(EntityEntry entry, DateTime dateTimeNow);
    }
}
