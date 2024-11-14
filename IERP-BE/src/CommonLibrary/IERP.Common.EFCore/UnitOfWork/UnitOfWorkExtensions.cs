using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using IERP.Common.Constants;
using IERP.Common.EFCore.DbAudits;
using IERP.Common.Extensions;

namespace IERP.Common.EFCore.UnitOfWork
{
    public static class UnitOfWorkExtensions
    {
        public static IServiceCollection RegisterUnitOfWork<TContext>(this IServiceCollection services) where TContext : BaseDbContext
        {
            services.AddScoped<IRepositoryFactory, UnitOfWork<TContext>>();
            services.AddScoped<IUnitOfWork<TContext>, UnitOfWork<TContext>>();
            services.AddScoped<IDbAuditHelper, DbAuditHelper>();
            return services;
        }

        public static string GetSchemaOfTableName<TEntity>(this DbContext dbContext)
        {
            return dbContext.Model.FindEntityType(typeof(TEntity))?.GetSchema();
        }

        public static string GetTableName<TEntity>(this DbContext dbContext)
        {
            return dbContext.Model.FindEntityType(typeof(TEntity))?.GetTableName();
        }

        public static bool IsDeadLockException(Exception ex)
        {
            var sqlException = ex as SqlException;
            return (sqlException != null && (sqlException.Number == 1205 || sqlException.Message.Contains("deadlocked"))) || ex.Message.Contains("deadlocked");
        }

        public static void DetachAllEntities(this DbContext dbDbContext)
        {
            var changedEntriesCopy = dbDbContext.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added ||
                            e.State == EntityState.Modified ||
                            e.State == EntityState.Deleted)
                .ToList();

            foreach (var entry in changedEntriesCopy)
                entry.State = EntityState.Detached;
        }

        public static int BulkSaveChangeWithTransactions(this DbContext dbDbContext, Func<SqlConnection, SqlTransaction, SqlCommand, int> action, bool detachedAfterComplete = false)
        {
            return RetryExtension.DoRetryReturnResult<int>(() =>
            {
                int rowEffects = 0;
                var sqlConn = (SqlConnection)dbDbContext.Database.GetDbConnection();
                if (sqlConn.State != ConnectionState.Open)
                {
                    sqlConn.Open();
                }
                using (SqlTransaction trans = sqlConn.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand(string.Empty, sqlConn, trans))
                    {
                        cmd.CommandTimeout = CommonConstants.DbBulkUpdateTimeout;
                        try
                        {
                            rowEffects = action.Invoke(sqlConn, trans, cmd);
                            // insert 

                            trans.Commit();

                            if (detachedAfterComplete)
                            {
                                dbDbContext.DetachAllEntities();
                            }
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw;
                        }
                        finally
                        {
                            sqlConn.Close();
                        }
                    }
                }
                return rowEffects;
            }, (ex) => IsDeadLockException(ex), TimeSpan.FromSeconds(10), 3);
        }
    }
}
