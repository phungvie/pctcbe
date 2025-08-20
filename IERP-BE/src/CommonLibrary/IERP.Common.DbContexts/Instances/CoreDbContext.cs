using Microsoft.EntityFrameworkCore;
using IERP.Common.EFCore;
using IERP.Common.EFCore.DbAudits;
using IERP.Common.Models.Common;
using IERP.Common.Models.Identity;
using IERP.Common.Models.Main;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Core.Entities.Main;

namespace IERP.Common.DbContexts.Instances
{
    public class CoreDbContext : BaseDbContext
    {
        public CoreDbContext(
            DbContextOptions<CoreDbContext> options,
            IDbAuditHelper dbAuditHelper) : base(options, dbAuditHelper)
        {
        }

        #region common

        public DbSet<SystemEntity> System { get; set; }
		public DbSet<ShortAppUser> AppUsers { get; set; }

        public DbSet<ShortAppUserGroup> AppUserGroups { get; set; }

        public DbSet<UserDataPermission> UserDataPermissions { get; set; }

        public DbSet<XlsxReaderConfig> XlsxReaderConfigs { get; set; }

        public DbSet<XlsxReaderSetProperty> XlsxReaderSetProperties { get; set; }

        public DbSet<XlsxWriterConfig> XlsxWriterConfigs { get; set; }

        public DbSet<XlsxWriterColumn> XlsxWriterColumns { get; set; }

        public DbSet<XlsxWriterSPParam> XlsxWriterSPParams { get; set; }

        public DbSet<ConfigText> ConfigTexts { get; set; }

        public DbSet<TemplateConfig> TemplateConfigs { get; set; }

        public DbSet<SystemConfigurationData> SystemConfigurationDatas { get; set; }

        public DbSet<ConfigNumbering> ConfigNumberings { get; set; }

        public DbSet<ConfigNumberingKeyword> ConfigNumberingKeywords { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<TemplateUpload> TemplateUploads { get; set; }

        public DbSet<ReportPeriod> ReportPeriods { get; set; }

        public DbSet<RatingPoint> RatingPoints { get; set; }

        public DbSet<Question> Questions { get; set; }

        public DbSet<ShoppingCentre> ShoppingCentres { get; set; }

        public DbSet<NpsCriteria> NpsCriterias { get; set; }

        public DbSet<IndustryQuitRatio> IndustryQuitRatios { get; set; }

        public DbSet<DCDV03Detail> DCDV03Details { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Division> Divisions { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<CFCode> CFCodes { get; set; }

        public DbSet<DataWarehouse> DataWarehouses { get; set; }

        public DbSet<PeriodDataSourceConfig> PeriodDataSourceConfigs { get; set; }

        public DbSet<ConfigProcessData> ConfigProcessDatas { get; set; }

        public DbSet<ConfigProcessDataPer> ConfigProcessDataPers { get; set; }

        public DbSet<ConfigProcessDataSPParam> ConfigProcessDataSPParams { get; set; }

        public DbSet<ExecuteSPHistory> ExecuteSPHistories { get; set; }

        public DbSet<TypeOfActivityDetail> TypeOfActivityDetails { get; set; }

        #endregion common

        public virtual DbSet<Role> Roles { get; set; }

        public virtual DbSet<RoleOption> RoleOptions { get; set; }

        public virtual DbSet<UserRole> UserRoles { get; set; }

        public virtual DbSet<RoleRoleOption> RoleRoleOptions { get; set; }

        public virtual DbSet<MdTitle> MdTitles { get; set; }

        public DbSet<KT02Detail> KT02Details { get; set; }

        public DbSet<KT03Detail> KT03Details { get; set; }

        public DbSet<KT04Detail> KT04Details { get; set; }

        public DbSet<KT05Detail> KT05Details { get; set; }

        public DbSet<KT06Detail> KT06Details { get; set; }

        public DbSet<KT07Detail> KT07Details { get; set; }

        public DbSet<KT08Detail> KT08Details { get; set; }

        public DbSet<KT09Detail> KT09Details { get; set; }

        public DbSet<NS01Detail> NS01Details { get; set; }


        public DbSet<SA01Detail> SA01Details { get; set; }

        public DbSet<SA02Detail> SA02Details { get; set; }

        public DbSet<SA03Detail> SA03Details { get; set; }

        public DbSet<SA04Detail> SA04Details { get; set; }

        public DbSet<SA05Detail> SA05Details { get; set; }


        public DbSet<VH01Detail> VH01Details { get; set; }

        public DbSet<VH02Detail> VH02Details { get; set; }

        public DbSet<VH02FootfallDetail> VH02FootfallDetails { get; set; }

        public DbSet<VH03Detail> VH03Details { get; set; }

        public DbSet<VH04Detail> VH04Details { get; set; }

        public DbSet<VH05Detail> VH05Details { get; set; }

        public DbSet<VH06Detail> VH06Details { get; set; }

        public DbSet<CN01Detail> CN01Details {get; set;}
        public DbSet<CN02Detail> CN02Details {get; set;}
        public DbSet<CN03Detail> CN03Details {get; set;}
        public DbSet<CN04Detail> CN04Details {get; set;}
        public DbSet<HK01Detail> HK01Details {get; set;}
        public DbSet<HK02Detail> HK02Details {get; set;}
        public DbSet<KT01Detail> KT01Details {get; set;}
        public DbSet<AN01Detail> AN01Details {get; set;}
        public DbSet<AN02Detail> AN02Details {get; set;}
        public DbSet<AN03Detail> AN03Details {get; set;}
        public DbSet<CAPEX01Detail> CAPEX01Details {get; set;}
        public DbSet<CAPEX02Detail> CAPEX02Details {get; set;}
        public DbSet<CM01Detail> CM01Details {get; set;}
        public DbSet<TQ01Detail> TQ01Details {get; set;}

        #region Financial Plan
        public DbSet<KHTC04Detail> KHTC04Details { get; set; }

        public DbSet<KHTC05Detail> KHTC05Details { get; set; }

        public DbSet<KHTC06Detail> KHTC06Details { get; set; }

        public DbSet<KHTC07Detail> KHTC07Details { get; set; }

        public DbSet<KHTC08Detail> KHTC08Details { get; set; }

        public DbSet<KHTC09Detail> KHTC09Details { get; set; }

        public DbSet<KHTC10Detail> KHTC10Details { get; set; }

        public DbSet<KHTC11Detail> KHTC11Details { get; set; }

        public DbSet<KHTC12Detail> KHTC12Details { get; set; }

        public DbSet<KHTC07CashOutflow> KHTC07CashOutflows { get; set; }

        public DbSet<ReportCompany> ReportCompanies { get; set; }

        public DbSet<FinancialPlanExportHistory> FinancialPlanExportHistories { get; set; }
        #endregion Financial Plan

        #region Operational Report
        public DbSet<TK1Detail> TK01Details { get; set; }
        public DbSet<TK2Detail> TK02Details { get; set; }
        public DbSet<TTKD1Detail> TTKD01Details { get; set; }
        public DbSet<TTKD2Detail> TTKD02Details { get; set; }
        public DbSet<HTGH1Detail> HTGH01Details { get; set; }
        public DbSet<HTGH2Detail> HTGH02Details { get; set; }
        public DbSet<HTGH3Detail> HTGH03Details { get; set; }
        #endregion Operational Report
        #region Estimate Report
        public DbSet<UKQKD01Detail> UKQKD01Details { get; set; }
        public DbSet<UKQKD02Detail> UKQKD02Details { get; set; }
        public DbSet<UKQKD03Detail> UKQKD03Details { get; set; }
        public DbSet<UKQKD04Detail> UKQKD04Details { get; set; }
        public DbSet<UKQKD05Detail> UKQKD05Details { get; set; }
        public DbSet<UKQKD06Detail> UKQKD06Details { get; set; }
        public DbSet<UKQKD07Detail> UKQKD07Details { get; set; }
        public DbSet<UKQKD08Detail> UKQKD08Details { get; set; }
        public DbSet<KT10Detail> KT10Details { get; set; }
        public DbSet<EstimateExportHistory> EstimateExportHistories { get; set; }
        #endregion Estimate Report
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<ShortAppUser>();
            modelBuilder.Ignore<ShortAppUserGroup>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
