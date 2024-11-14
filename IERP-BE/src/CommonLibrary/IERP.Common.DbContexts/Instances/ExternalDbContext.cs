using Microsoft.EntityFrameworkCore;
using IERP.Common.EFCore;
using IERP.Common.EFCore.DbAudits;
using IERP.Common.Models.External;

namespace IERP.Common.DbContexts.Instances
{
    public class ExternalDbContext : BaseDbContext
    {
        public ExternalDbContext(
            DbContextOptions<ExternalDbContext> options,
            IDbAuditHelper dbAuditHelper) : base(options, dbAuditHelper)
        {
        }

        public DbSet<VReportVersion> VReportVersions { get; set; }

        public DbSet<VBPCVersion> VBPCVersions { get; set; }

        public DbSet<VCFCodeBPC> VCFCodeBPCs { get; set; }

        public DbSet<VCompany> VCompanies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<VReportVersion>(e =>
            {
                e.ToView("V_VERSION");
                e.HasNoKey();
            });
            modelBuilder.Entity<VBPCVersion>(e =>
            {
                e.ToView("V_BPC_VERSION");
                e.HasNoKey();
            });
            modelBuilder.Entity<VCFCodeBPC>(e =>
            {
                e.ToView("V_BPC_BQL");
                e.HasNoKey();
            });
            modelBuilder.Entity<VCompany>(e =>
            {
                e.ToView("V_COMPANIES");
                e.HasNoKey();
            });
        }
    }
}
