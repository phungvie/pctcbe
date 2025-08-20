using AutoMapper;
using System.Globalization;
using System.Runtime.Serialization;
using IERP.Application.Dtos.Account;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.External;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Common.Constants;
using IERP.Common.Enums;
using IERP.Common.Extensions;
using IERP.Common.Models.Common;
using IERP.Common.Models.External;
using IERP.Common.Models.Identity;
using IERP.Common.Models.Main;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Identity;
using IERP.Core.Entities.Main;
using IERP.Identity.Entities.Identity;
using IERP.Services.Helpers;
using CoreIndentity = IERP.Core.Entities.Identity;

namespace IERP.Application.Infrastructure.Mappers
{
    public class AppAutherMapperProfile : Profile
    {
        public AppAutherMapperProfile()
        {
            EntityToDtoMappingConfiguration();
            DtoToEntityMappingConfiguration();
        }

        private void EntityToDtoMappingConfiguration()
        {
            /// Indentity Mapping
            CreateMap<AppUser, UserDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ActivatedAt, entity => entity.MapFrom(prop => prop.ActivatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<UserStatus>()));
            CreateMap<AppUser, UserResultDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ActivatedAt, entity => entity.MapFrom(prop => prop.ActivatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<UserStatus>()));
            CreateMap<AppUser, AccountInfoDto>();
            CreateMap<UserGroup, UserGroupDto>();
            CreateMap<UserGroup, UserGroupResultDto>();
            CreateMap<Module, ModuleDto>();
            CreateMap<Feature, FeatureDto>();
            CreateMap<AppUser, UserShortDto>();
            /// Core Mapping
            CreateMap<CoreIndentity.AppUser, AppUserDto>();
            CreateMap<CoreIndentity.AppUser, UserShortDto>();
            CreateMap<ReportPeriod, ReportPeriodDto>()
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<PeriodStatus>()))
                .ForMember(dto => dto.FinancialPlanStatus, entity => entity.MapFrom(prop => prop.FinancialPlanStatus.ToDictionaryItemDto<PeriodStatus>()))
                .ForMember(dto => dto.OperationalManagementStatus, entity => entity.MapFrom(prop => prop.OperationalManagementStatus.ToDictionaryItemDto<PeriodStatus>()))
                .ForMember(dto => dto.EstimateBusinessResultStatus, entity => entity.MapFrom(prop => prop.EstimateBusinessResultStatus.ToDictionaryItemDto<PeriodStatus>()))

                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<PeriodType>()));

            CreateMap<TemplateUpload, TemplateUploadResultDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<TemplateUploadStatus>()))
                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<TemplateUploadType>()))
                .ForMember(dto => dto.ApproveDate, entity => entity.MapFrom(prop => prop.ApproveDate.ToSecondsTimestamp()))
				.ForMember(dto => dto.ExpiryDate, entity => entity.MapFrom(prop => prop.ExpiryDate.ToSecondsTimestamp()))				
				.ForMember(dto => dto.ShoppingCenter, entity => entity.MapFrom(prop => prop.ShoppingCentre));

            CreateMap<ConfigNumbering, ConfigNumberingDto>();

            CreateMap<TemplateUpload, TemplateUploadDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<TemplateUploadStatus>()))
                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<TemplateUploadType>()))
                .ForMember(dto => dto.ApproveDate, entity => entity.MapFrom(prop => prop.ApproveDate.ToSecondsTimestamp()))
                .ForMember(dto => dto.ShoppingCenter, entity => entity.MapFrom(prop => prop.ShoppingCentre));

            CreateMap<XlsxReaderColumn, ValidationRuleDto>()
                .ForMember(dto => dto.TableIndex, entity => entity.MapFrom(prop => prop.ValidationDTIndex));

            CreateMap<RatingPoint, RatingPointDto>()
                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<RatingType>()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<RatingStatus>()))
                .ForMember(dto => dto.IsActive, entity => entity.MapFrom(prop => prop.IsActive ?? false));

            CreateMap<Question, QuestionDto>()
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<QuestionStatus>()))
                .ForMember(dto => dto.IsActive, entity => entity.MapFrom(prop => prop.IsActive ?? false));

            CreateMap<ShoppingCentre, ShoppingCentreShortDto>();

            CreateMap<ShoppingCentre, ShoppingCentreDto>()
                .ForMember(dto => dto.OpeningDate, entity => entity.MapFrom(prop => prop.OpeningDate.ToSecondsTimestamp()));

            CreateMap<NpsCriteria, NpsCriteriaDto>()
                .ForMember(dto => dto.IsActive, entity => entity.MapFrom(prop => prop.IsActive ?? false))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<NpsCriteriaStatus>()));

            CreateMap<IndustryQuitRatio, IndustryQuitRatioDto>();

            CreateMap<VH02FootfallDetail, VH02FootfallDetailDto>()
                .ForMember(dto => dto.Date, entity => entity.MapFrom(prop => prop.Date.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<VH02FootfallStatus>()));

            CreateMap<VH02FootfallDetail, VH02FootfallDetailOverviewItemDto>()
                .ForMember(dto => dto.Date, entity => entity.MapFrom(prop => prop.Date.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<VH02OverviewStatus>()));

            CreateMap<Notification, NotificationDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ModifiedAt, entity => entity.MapFrom(prop => prop.ModifiedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.RefDate, entity => entity.MapFrom(prop => prop.RefDate.ToSecondsTimestamp()));

            CreateMap<DCDV03Detail, DCDV03DetailDto>();
            CreateMap<ShortAppUser, AppUserDto>();
            CreateMap<DCDV03DetailQuestion, DCDV03DetailQuestionDto>();
            CreateMap<Company, CompanyDto>();
            CreateMap<Department, DepartmentDto>();
            CreateMap<Division, DivisionDto>();
            CreateMap<MdTitle, MdTitleDto>();
            CreateMap<SystemEntity, SystemDto>();
            CreateMap<Log, LogDto>();
            CreateMap<Role, RoleDto>();
            CreateMap<CFCode, CFCodeDto>()
                .ForMember(dto => dto.ActionType, entity => entity.MapFrom(prop => prop.ActionType.ToDictionaryItemDto<CFCodeActionType>()))
                .ForMember(dto => dto.CFType, entity => entity.MapFrom(prop => prop.CFType.ToDictionaryItemDto<CFType>()))
                .ForMember(dto => dto.CFGroup, entity => entity.MapFrom(prop => prop.CFGroup.ToDictionaryItemDto<CFGroup>()));
            CreateMap<DataWarehouse, DataWarehouseDto>();
            CreateMap<TemplateConfig, TemplateConfigDto>();
            CreateMap<VReportVersion, VReportVersionDto>()
                .ForMember(dto => dto.ReportDate, entity => entity.MapFrom(prop => prop.ReportDate.ToIso8601String()));

            CreateMap<PeriodDataSourceConfig, PeriodDataSoureConfigDto>()
                .ForMember(dto => dto.ReportDate, entity => entity.MapFrom(prop => prop.ReportDate.ToIso8601String()));

            CreateMap<ConfigProcessData, ConfigProcessDataDto>()
                .ForMember(dto => dto.ActionName, entity => entity.MapFrom(prop => prop.ActionName.Trim()))
                .ForMember(dto => dto.ButtonName, entity => entity.MapFrom(prop => prop.ButtonName.Trim()))
                .ForMember(dto => dto.UserGroupPers, entity => entity.MapFrom(prop => prop.ConfigProcessDataPers.Select(x => x.UserGroup).ToArray()));
            CreateMap<ConfigProcessData, ConfigProcessDataResultDto>()
                .ForMember(dto => dto.UserGroupPers, entity => entity.MapFrom(prop => prop.ConfigProcessDataPers.Select(x => x.UserGroup).ToArray()));
            CreateMap<ConfigProcessDataPer, ConfigProcessDataPerDto>();
            CreateMap<ConfigProcessDataSPParam, ConfigProcessDataSPParamDto>();
            CreateMap<ShortAppUserGroup, UserGroupShortDto>();
            CreateMap<ExecuteSPHistory, ExecuteSPHistoryDto>()
                 .ForMember(dto => dto.ExecutedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()));
            CreateMap<VCompany, VCompanyDto>();
            CreateMap<ReportCompany, ReportCompanyDto>()
                .ForMember(dto => dto.FromPeriod, entity => entity.MapFrom(prop => prop.FromPeriod.ToIso8601String()))
                .ForMember(dto => dto.ToPeriod, entity => entity.MapFrom(prop => prop.ToPeriod.ToIso8601String()));

            CreateMap<TypeOfActivityDetail, TypeOfActivityDetailDto>();
            CreateMap<VBPCVersion, VBPCVersionDto>();
            CreateMap<TemplateUpload, CashOutflowResultDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<TemplateUploadStatus>()))
                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<TemplateUploadType>()));

            CreateMap<TemplateUpload, CashOutflowDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<TemplateUploadStatus>()))
                .ForMember(dto => dto.Type, entity => entity.MapFrom(prop => prop.Type.ToDictionaryItemDto<TemplateUploadType>()));

            CreateMap<FinancialPlanExportHistory, FinancialPlanExportHistoryDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ModifiedAt, entity => entity.MapFrom(prop => prop.ModifiedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ApprovedAt, entity => entity.MapFrom(prop => prop.ApprovedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ReportDate, entity => entity.MapFrom(prop => prop.ReportDate.ToIso8601String()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<FinancialPlanExportStatus>()));
             CreateMap<EstimateExportHistory, EstimateExportHistoryDto>()
                .ForMember(dto => dto.CreatedAt, entity => entity.MapFrom(prop => prop.CreatedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ModifiedAt, entity => entity.MapFrom(prop => prop.ModifiedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ApprovedAt, entity => entity.MapFrom(prop => prop.ApprovedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ConfirmedAt, entity => entity.MapFrom(prop => prop.ConfirmedAt.ToSecondsTimestamp()))
                .ForMember(dto => dto.ReportDate, entity => entity.MapFrom(prop => prop.ReportDate.ToIso8601String()))
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => prop.Status.ToDictionaryItemDto<EstimateExportStatus>()));
        }

        private void DtoToEntityMappingConfiguration()
        {
            CreateMap<UserCreateDto, AppUser>()
                .ForMember(entity => entity.Status, dto => dto.MapFrom(prop => UserStatus.Active.ToString()))
                .ForMember(entity => entity.UserGroupId, dto => dto.MapFrom(prop => prop.UserGroupId));

            CreateMap<UserUpdateDto, AppUser>()
                .ForMember(entity => entity.UserGroupId, dto => dto.MapFrom(prop => prop.UserGroupId));

            CreateMap<AccountUpdateDto, AppUser>();

            CreateMap<UserUpdatePassword, AppUser>();

            CreateMap<UserGroupCreateDto, UserGroup>();
            CreateMap<UserGroupUpdateDto, UserGroup>();

            CreateMap<RatingPointCreateDto, RatingPoint>();
            CreateMap<RatingPointUpdateDto, RatingPoint>();

            CreateMap<QuestionUpdateDto, Question>();

            CreateMap<ShoppingCentreUpdateDto, ShoppingCentre>()
                .ForMember(dto => dto.OpeningDate, entity => entity.MapFrom(prop => prop.OpeningDate.FromUnixTimeStamp()))
                .ForMember(dto => dto.OpeningYear, entity => entity.MapFrom(prop => prop.OpeningDate.FromUnixTimeStamp().Value.Year));

            CreateMap<NpsCriteriaCreateDto, NpsCriteria>();
            CreateMap<NpsCriteriaUpdateDto, NpsCriteria>();

            CreateMap<IndustryQuitRatioUpdateDto, IndustryQuitRatio>();

            CreateMap<VH02FootfallDetailCreateDto, VH02FootfallDetail>()
                .ForMember(dto => dto.Status, entity => entity.MapFrom(prop => VH02FootfallStatus.New.ToString()))
                .ForMember(dto => dto.Date, entity => entity.MapFrom(prop => prop.Date.FromUnixTimeStamp()));
            CreateMap<VH02FootfallDetailUpdateDto, VH02FootfallDetail>()
                .ForMember(dto => dto.Date, entity => entity.MapFrom(prop => prop.Date.FromUnixTimeStamp()));

            CreateMap<NotificationCreateDto, Notification>();
            CreateMap<CompanyCreateDto, Company>()
                .ForMember(dto => dto.No, entity => entity.MapFrom(prop => prop.No.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            CreateMap<CompanyUpdateDto, Company>()
                .ForMember(dto => dto.No, entity => entity.MapFrom(prop => prop.No.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));

            CreateMap<SystemCreateDto, SystemEntity>()
            				.ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
            				.ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            			CreateMap<SystemUpdateDto, SystemEntity>()
            				.ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
            				.ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
                        CreateMap<LogCreateDto, Log>()
                            .ForMember(dto => dto.Path, entity => entity.MapFrom(prop => prop.Path))
                            .ForMember(dto => dto.Action, entity => entity.MapFrom(prop => prop.Action))
            				.ForMember(dto => dto.Status_code, entity => entity.MapFrom(prop => prop.StatusCode));
            			CreateMap<LogUpdateDto, Log>()
            				.ForMember(dto => dto.Path, entity => entity.MapFrom(prop => prop.Path))
            				.ForMember(dto => dto.Action, entity => entity.MapFrom(prop => prop.Action))
            				.ForMember(dto => dto.Status_code, entity => entity.MapFrom(prop => prop.StatusCode));


            CreateMap<DepartmentCreateDto, Department>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            CreateMap<DepartmentUpdateDto, Department>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));

            CreateMap<DivisionCreateDto, Division>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            CreateMap<DivisionUpdateDto, Division>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));

            CreateMap<RoleCreateDto, Role>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()))
                .ForMember(dto => dto.SystemId, entity => entity.MapFrom(prop => prop.SystemId))
                .ForMember(dto => dto.CompanyId, entity => entity.MapFrom(prop => prop.CompanyId));
            CreateMap<RoleUpdateDto, Role>()
                .ForMember(dto => dto.Code, entity => entity.MapFrom(prop => prop.Code.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()))
                .ForMember(dto => dto.SystemId, entity => entity.MapFrom(prop => prop.SystemId))
                .ForMember(dto => dto.CompanyId, entity => entity.MapFrom(prop => prop.CompanyId));

            CreateMap<MdTitleCreateDto, MdTitle>()
                                    .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
                                CreateMap<MdTitleUpdateDto, MdTitle>()
                                    .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));

            CreateMap<CFCodeCreateDto, CFCode>()
                .ForMember(dto => dto.No, entity => entity.MapFrom(prop => prop.No.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            CreateMap<CFCodeUpdateDto, CFCode>()
                .ForMember(dto => dto.No, entity => entity.MapFrom(prop => prop.No.Trim()))
                .ForMember(dto => dto.Name, entity => entity.MapFrom(prop => prop.Name.Trim()));
            CreateMap<DataWarehouseUpdateDto, DataWarehouse>();
            CreateMap<XlsxReaderColumn, ColumnViewerDto>()
                .ForMember(dto => dto.DataType, entity => entity.MapFrom(prop => prop.DataType))
                .ForMember(dto => dto.NumberFormat, entity => entity.MapFrom(prop => string.Empty))
                .ForMember(dto => dto.ColumnName, entity => entity.MapFrom(prop => prop.MapToProperyName))
                .ForMember(dto => dto.ColumnCaption, entity => entity.MapFrom(prop => prop.ColumnName))
                .ForMember(dto => dto.ConfigTextGroup, entity => entity.MapFrom(prop => prop.ConfigTextGroup));

            CreateMap<PeriodDataSoureConfigDto, PeriodDataSourceConfig>()
                .ForMember(dto => dto.ReportDate, entity => entity.MapFrom(prop => prop.ReportDate.FromIso8601String()));

            CreateMap<ConfigProcessDataCreateDto, ConfigProcessData>()
                .ForMember(dto => dto.ActionName, entity => entity.MapFrom(prop => prop.ActionName.Trim()))
                .ForMember(dto => dto.ButtonName, entity => entity.MapFrom(prop => prop.ButtonName.Trim()))
                .ForMember(dto => dto.ConfigProcessDataSPParams, entity => entity.Ignore());
            CreateMap<ConfigProcessDataUpdateDto, ConfigProcessData>()
                .ForMember(dto => dto.ActionName, entity => entity.MapFrom(prop => prop.ActionName.Trim()))
                .ForMember(dto => dto.ButtonName, entity => entity.MapFrom(prop => prop.ButtonName.Trim()))
                .ForMember(dto => dto.ConfigProcessDataSPParams, entity => entity.Ignore());
            CreateMap<ConfigProcessDataPerDto, ConfigProcessDataPer>()
                .ForMember(dto => dto.UserGroupId, entity => entity.MapFrom(prop => prop.UserGroup.Id));
            CreateMap<ConfigProcessDataPerCreateDto, ConfigProcessDataPer>();
            CreateMap<ConfigProcessDataSPParamDto, ConfigProcessDataSPParam>();

            CreateMap<ReportCompanyCreateDto, ReportCompany>()
                .ForMember(dto => dto.FromPeriod, entity => entity.MapFrom(prop => prop.FromPeriod.FromIso8601String()))
                .ForMember(dto => dto.ToPeriod, entity => entity.MapFrom(prop => prop.ToPeriod.FromIso8601String()));

            CreateMap<ReportCompanyUpdateDto, ReportCompany>()
                .ForMember(dto => dto.FromPeriod, entity => entity.MapFrom(prop => prop.FromPeriod.FromIso8601String()))
                .ForMember(dto => dto.ToPeriod, entity => entity.MapFrom(prop => prop.ToPeriod.FromIso8601String()));

            CreateMap<AN03Detail, TicketTypeDto>();
            CreateMap<TicketCreateDto, AN03Detail>();
            CreateMap<TicketUpdateDto, AN03Detail>();

            CreateMap<TQ01Detail, RatingCoefficientDto>();
            CreateMap<RatingCoefficientCreateDto, TQ01Detail>();
            CreateMap<RatingCoefficientUpdateDto, TQ01Detail>();

        }
    }
}
