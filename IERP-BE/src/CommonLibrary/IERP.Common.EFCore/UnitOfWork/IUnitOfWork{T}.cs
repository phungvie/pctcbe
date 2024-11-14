using Microsoft.EntityFrameworkCore.Storage;

namespace IERP.Common.EFCore.UnitOfWork
{
    public interface IUnitOfWork<TContext> : IUnitOfWork where TContext : BaseDbContext
    {
        Task<int> CompleteAsync(bool ensureAutoHistory = false, IDbContextTransaction? transaction = null, params IUnitOfWork[] unitOfWorks);

        Task BulkSaveChangesAsync(IDbContextTransaction? transaction = null, params IUnitOfWork[] unitOfWorks);
    }
}
