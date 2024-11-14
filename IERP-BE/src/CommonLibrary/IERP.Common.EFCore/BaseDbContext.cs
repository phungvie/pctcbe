using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Data;
using System.Linq.Expressions;
using System.Reflection;
using IERP.Common.EFCore.DbAudits;
using IERP.Common.EntityInterface;

namespace IERP.Common.EFCore
{
    public class BaseDbContext : DbContext
    {
        private static readonly MethodInfo ConfigureGlobalFiltersMethodInfo = typeof(BaseDbContext).GetMethod(nameof(ConfigureGlobalFilters), BindingFlags.Instance | BindingFlags.NonPublic);

        private readonly IDbAuditHelper dbAuditHelper;

        protected BaseDbContext(
            DbContextOptions options,
            IDbAuditHelper dbAuditHelper
        )
           : base(options)
        {
            this.dbAuditHelper = dbAuditHelper;
        }

        public IQueryable<Guid> TempObjectIds => Set<TempIdQueryData>().Select(t => t.Id);

        public IQueryable<string> TempObjectNos => Set<TempNoQueryData>().Select(t => t.No);

        public IQueryable<TempDateQueryData> TempDateQueryDatas => Set<TempDateQueryData>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                ConfigureGlobalFiltersMethodInfo
                    .MakeGenericMethod(entityType.ClrType)
                    .Invoke(this, new object[] { modelBuilder, entityType });
            }

            modelBuilder.Entity<TempIdQueryData>().ToView($"#{nameof(TempIdQueryData)}");

            modelBuilder.Entity<TempDateQueryData>().ToView($"#{nameof(TempDateQueryData)}");

            modelBuilder.Entity<TempNoQueryData>().ToView($"#{nameof(TempNoQueryData)}");
        }

        public override int SaveChanges()
        {
            try
            {
                ApplyAuditConcepts();
                var result = base.SaveChanges();

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DBConcurrencyException(ex.Message, ex);
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                ApplyAuditConcepts();
                var result = await base.SaveChangesAsync(cancellationToken);
                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DBConcurrencyException(ex.Message, ex);
            }
        }

        protected virtual void ApplyAuditConcepts()
        {
            var dateTimeNow = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries().ToList())
            {
                dbAuditHelper.ApplyAuditConcepts(entry, dateTimeNow);
            }
        }

        protected void ConfigureGlobalFilters<TEntity>(ModelBuilder modelBuilder, IMutableEntityType entityType)
             where TEntity : class
        {
            if (entityType.BaseType == null && ShouldFilterEntity<TEntity>(entityType))
            {
                var filterExpression = CreateFilterExpression<TEntity>();
                if (filterExpression != null)
                {
                    modelBuilder.Entity<TEntity>().HasQueryFilter(filterExpression);
                }
            }
        }

        protected virtual bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType) where TEntity : class
        {
            if (typeof(ISoftDeletableEntity).IsAssignableFrom(typeof(TEntity)))
            {
                return true;
            }

            return false;
        }

        protected virtual Expression<Func<TEntityBase, bool>> CreateFilterExpression<TEntityBase>()
            where TEntityBase : class
        {
            Expression<Func<TEntityBase, bool>> expression = null;

            if (typeof(ISoftDeletableEntity).IsAssignableFrom(typeof(TEntityBase)))
            {
                Expression<Func<TEntityBase, bool>> softDeleteFilter = e => !((ISoftDeletableEntity)e).IsDeleted;
                expression = softDeleteFilter;
            }
            return expression;
        }

    }
}
