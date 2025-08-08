using Microsoft.EntityFrameworkCore;
using IERP.Common.EFCore;
using IERP.Common.EFCore.DbAudits;
using IERP.Core.Entities.Identity;
using IERP.Identity.Entities.Identity;
using IERP.Common.Models.Identity;

namespace IERP.Common.DbContexts.Instances
{
    public class AuthDbContext : BaseDbContext
    {
        public AuthDbContext(
            DbContextOptions<AuthDbContext> options,
            IDbAuditHelper dbAuditHelper) : base(options, dbAuditHelper)
        {
        }
        public virtual DbSet<UserInfo> UserInfos { get; set; }
        public virtual DbSet<MdTitle> MdTitles { get; set; }
        public virtual DbSet<Log> Log { get; set; }
		public virtual DbSet<Feature> Features { get; set; }

        public virtual DbSet<Module> Modules { get; set; }

        public virtual DbSet<UserGroupFeature> UserGroupFeatures { get; set; }

        public virtual DbSet<UserGroup> UserGroups { get; set; }

        public virtual DbSet<UserRefreshToken> UserRefreshTokens { get; set; }

        public virtual DbSet<AppUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserGroupFeature>(vo =>
            {
                vo.HasKey(k => new { k.UserGroupId, k.FeatureId });
            });
			modelBuilder.Entity<AppUser>()
	            .Property(u => u.SystemId)
	            .HasColumnName("FK_SystemId");
        }
    }
}
