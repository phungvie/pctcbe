using AutoMapper;
using Dapper;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.Drawing;
using Syncfusion.XlsIO;
using System.Data;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Main;
using IERP.Application.Dtos.Main.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Application.Interfaces.Common;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Helpers;
using IERP.Common.Libraries.LockProvider;
using IERP.Common.Models.Identity;
using IERP.Common.Models.Main;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Core.Entities.Main;
using IERP.Services.Helpers;
using IERP.Services.Implementations;

namespace IERP.Application.Services.Implementations
{
    public class FinancialPlanService : IFinancialPlanService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        private readonly ILogger<FinancialPlanService> _logger;

        private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly INotificationService _notificationService;

        private readonly INumberingService _numberingService;

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        private IRepository<ShortAppUser> _appUserRepository => _coreUnitOfWork.GetRepository<ShortAppUser>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<FinancialPlanExportHistory> _historyRepository => _coreUnitOfWork.GetRepository<FinancialPlanExportHistory>();

        private static ConcurrentThreadLocker<string> _lockInstance = new ConcurrentThreadLocker<string>();

        public FinancialPlanService(
           IUnitOfWork<CoreDbContext> coreUnitOfWork,
           IUnitOfWork<ExternalDbContext> externalUnitOfWork,
           IMapper mapper,
           IApiSession currentSession,
           INumberingService numberingService,
           INotificationService notificationService,
           IMenoryCacheManager menoryCacheManager,
           ILogger<FinancialPlanService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _externalUnitOfWork = externalUnitOfWork;
            _currentSession = currentSession;
            _menoryCacheManager = menoryCacheManager;
            _numberingService = numberingService;
            _notificationService = notificationService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FileDescription> ExportDataAsync(DateTime reportDate, int beginYear)
        {
            if (!_currentSession.UserId.HasValue)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var user = await _appUserRepository.FindByIdAsync(_currentSession.UserId);
            if (user == null)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (!(reportDate.Year == beginYear || beginYear == reportDate.Year - 1))
                throw new BusinessException($"Outside the allowed year range!", AppErrorCode.OUTSIDE_OF_RANGE_YEAR);

            var queryKeyParams = new DynamicParameters();
            queryKeyParams.Add("year", reportDate.Year, DbType.Int32);
            queryKeyParams.Add("month", reportDate.Month, DbType.Byte);
            queryKeyParams.Add("username", user.Username, DbType.String);

            var executionKey = await _externalUnitOfWork.Connection.QueryFirstAsync<string>(
                "[dbo].[usp_GroupEtl_Khtc]",
                queryKeyParams,
                commandType: CommandType.StoredProcedure);

            var queryDataParams = new DynamicParameters();
            queryDataParams.Add("executionKey", executionKey, DbType.String);
            queryDataParams.Add("startYear", beginYear, DbType.Int32);
            var endYear = beginYear + 3;

            var dataOfSheetKhtc03Total = BuildDataOfSheet("[dbo].[usp_Khtc_3KhtcRieng_Total]", queryDataParams);
            var dataOfSheetKhtc03Details = BuildDataOfSheet("[dbo].[usp_Khtc_3KhtcRieng_Detail]", queryDataParams);
            var dataOfSheetKhtc04Total = BuildDataOfSheet("[dbo].[usp_Khtc_4SoSanhTtKh_Total]", queryDataParams);
            var dataOfSheetKhtc04Details = BuildDataOfSheet("[dbo].[usp_Khtc_4SoSanhTtKh_Detail]", queryDataParams);
            var dataOfSheetKhtc05Details = BuildDataOfSheet("[dbo].[usp_Khtc_5SoDu]", queryDataParams);
            var dataOfSheetKhtc06Total = BuildDataOfSheet("[dbo].[usp_Khtc_6Data_Total]", queryDataParams);
            var dataOfSheetKhtc06Details = BuildDataOfSheet("[dbo].[usp_Khtc_6Data_Detail]", queryDataParams);
            var dataOfSheetKhtc07Details = BuildDataOfSheet("[dbo].[usp_Khtc_7Tmnb]", queryDataParams);

            var fileName = Path.Combine($"{FeatureName.ReportFinancialPlan}-{SequentialGuid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var fullFilePath = Path.Combine(_appSettings.TemplateFolderName, fileName);
            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 10;

                BuildSheet_R3KHTCSeparate(workbook, dataOfSheetKhtc03Total, dataOfSheetKhtc03Details, reportDate, beginYear, endYear);
                BuildSheet_R4CompareTTKH(workbook, dataOfSheetKhtc04Total, dataOfSheetKhtc04Details, reportDate, beginYear, endYear);
                BuildSheet_R5Balance(workbook, dataOfSheetKhtc05Details, reportDate, beginYear, endYear);
                BuildSheet_R6Data(workbook, dataOfSheetKhtc06Total, dataOfSheetKhtc06Details, reportDate, beginYear, endYear);
                BuildSheet_R7TMNB(workbook, dataOfSheetKhtc07Details, reportDate, beginYear, endYear);

                //Saving the workbook as stream
                FileStream stream = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite);
                workbook.SaveAs(stream);
                workbook.SaveAs(ms);
                stream.Dispose();
            }
            var history = new FinancialPlanExportHistory()
            {
                FileUrl = fileName,
                ReportDate = reportDate,
                BeginYear = beginYear,
                EndYear = endYear,
                Status = FinancialPlanExportStatus.AwaitConfirmed.ToString(),
                ExecutionKey = executionKey,
                Version = ""
            };
            var isSuccess = false;
            string lockInstanceKey = $"GenerateNo_{FeatureName.ReportFinancialPlan}_{reportDate.ToSecondsTimestamp()}";
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    history.Version = await GetVersion(lockInstanceKey, FeatureName.ReportFinancialPlan, reportDate);
                    history.Name = $"KHTC Tháng {reportDate.Date.ToString("MM/yyyy")}_{history.Version}.xlsx";
                    await _historyRepository.InsertAsync(history);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    await transaction.CommitAsync();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
                finally
                {
                    _lockInstance.Release(lockInstanceKey);
                }
            }
            return new FileDescription
            {
                ContentType = CommonConstants.XlsxContentType,
                Data = ms.ToArray(),
                FileName = history.Name
            };
        }

        private async Task<string> GetVersion(string lockInstanceKey, string templateUploadType, DateTime reportDate)
        {
            _logger.LogInformation("Begin: GetVersion");
            GenerateNumberingDto configNumbering = null;
            await _lockInstance.WaitAsync(lockInstanceKey, CommonConstants.DefaultLockInMilliseconds);
            try
            {
                string prefix = $"{reportDate.ToString("yyyy")}.{reportDate.ToString("MM")}.{{count}}";
                string numberingType = $"{templateUploadType}_{reportDate.ToString("yyyy")}.{reportDate.ToString("MM")}";
                configNumbering = await GenerateVersion(numberingType, prefix);
            }
            catch (Exception)
            {
                _lockInstance.Release(lockInstanceKey);
                _logger.LogError("ERROR: Cann't get version.");
            }
            _logger.LogInformation("End: GetVersion");
            return configNumbering.NewObjectNo;
        }

        public async Task<GenerateNumberingDto> GenerateVersion(string numberingType, string prefix)
        {
            _logger.LogInformation("Begin: GenerateVersion");
            var count = 0;
            var isCreated = false;
            var configNumbering = await _numberingRepository.Query(x => x.Type == numberingType).FirstOrDefaultAsync();

            if (configNumbering == null)
            {
                isCreated = true;
                configNumbering = new ConfigNumbering()
                {
                    Type = numberingType,
                    Prefix = prefix,
                    StartNumber = "1"
                };
            }
            string newObjectNo = configNumbering.Prefix;
            var startNumber = 0;
            int.TryParse(configNumbering.StartNumber, out startNumber);
            do
            {
                newObjectNo = newObjectNo.Replace(NumberingKeyword.Count, startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0'));
                startNumber++;

                count++;
                if (count > CommonConstants.LimitLoop)
                    throw new BusinessException("Can not generate no", AppErrorCode.CAN_NOT_GENERATE_NO);
            }
            while (await _historyRepository.CountAsync(o => o.Version == newObjectNo) > 0);

            configNumbering.StartNumber = startNumber.ToString().PadLeft(configNumbering.StartNumber.Length, '0');
            var generateNumbering = new GenerateNumberingDto();
            generateNumbering.NewObjectNo = newObjectNo;
            generateNumbering.Numbering = _mapper.Map<ConfigNumberingDto>(configNumbering);
            generateNumbering.Type = numberingType;
            if (isCreated == true)
                await _numberingRepository.InsertAsync(configNumbering);
            else
                await _numberingRepository.UpdateAsync(configNumbering);
            _logger.LogInformation("End: GenerateVersion");
            return generateNumbering;
        }

        public void BuildSheet_R3KHTCSeparate(IWorkbook workbook, DataTable dataOfTotal, DataTable dataOfDetail, DateTime reportDate, int beginYear, int endYear)
        {
            var writerConfigOfTotal = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == "R3_KHTCSeparateTotal");
            var writerConfigOfDetail = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == "R3_KHTCSeparate");
            var configColumnOfTotal = writerConfigOfTotal?.XlsxWriterColumns?.ToList();
            var configColumnOfDetails = writerConfigOfDetail.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("3_KHTC rieng");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColorRGB = Color.FromArgb(210, 61, 52);
            sheet.IsGridLinesVisible = false;

            sheet.Range["C1:F1"].Merge();
            sheet.Range["C1:F1"].Text = "Công ty CP Vincom Retail";
            sheet.Range["C1:F1"].CellStyle.Font.Size = 13;
            sheet.Range["C1:F1"].CellStyle.Font.RGBColor = Color.FromArgb(210, 61, 52);
            sheet.Range["C1:F1"].CellStyle.Font.Bold = true;
            sheet.Range["C1:F1"].CellStyle.Color = Color.FromArgb(196, 215, 155);
            sheet.Range["C1:F1"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["C1:F1"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["C1:F1"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["C1:F1"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;

            sheet.Range["C2"].Text = "BẢNG THEO DÕI LUỒNG TIỀN HÀNG THÁNG";
            sheet.Range["C2"].CellStyle.Font.Bold = true;
            sheet.Range["C2"].CellStyle.Font.Size = 12;

            sheet.Range["E4"].Text = "KẾ HOẠCH THÁNG";
            sheet.Range["E4"].CellStyle.Font.Size = 11;
            sheet.Range["E4"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["E4"].CellStyle.Font.Bold = true;

            sheet.Range["I4"].Text = "T" + reportDate.ToString("MM/yy");
            sheet.Range["I4"].CellStyle.Font.Size = 11;
            sheet.Range["I4"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["I4"].CellStyle.Color = Color.Yellow;
            sheet.Range["I4"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I4"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I4"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I4"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;

            sheet.Range["E5"].Text = "Ngày cập nhật";
            sheet.Range["E6"].Text = "Đơn vị tính";
            sheet.Range["I6"].Text = "Đồng";
            sheet.Range["E10"].Text = "Số dư tiền khả dụng theo báo cáo tài chính";
            sheet.Range["E11"].Text = "Kiểm tra số dư";
            sheet.Range["E12"].Text = "Checking: phải bằng 0/TRUE";

            //Create Sheet Header
            #region Create Sheet Header
            //Defining header style
            IStyle headerStyle = workbook.Styles.Add("R3_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(217, 217, 217);
            headerStyle.Font.Bold = true;
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["A13:A15"].Merge();
            sheet.Range["A13:A15"].Text = "Level";
            sheet.Range["A13:A15"].CellStyle = headerStyle;
            sheet.Range["A13:A15"].ColumnWidth = 8;
            sheet.Range["A13:A15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["B13:B15"].Merge();
            sheet.Range["B13:B15"].Text = "Tên Level 4";
            sheet.Range["B13:B15"].CellStyle = headerStyle;
            sheet.Range["B13:B15"].ColumnWidth = 22;
            sheet.Range["B13:B15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["C13:C15"].Merge();
            sheet.Range["C13:C15"].Text = "Tên Level 3";
            sheet.Range["C13:C15"].CellStyle = headerStyle;
            sheet.Range["C13:C15"].ColumnWidth = 34;
            sheet.Range["C13:C15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["D13:D15"].Merge();
            sheet.Range["D13:D15"].Text = "Tên Level 2";
            sheet.Range["D13:D15"].CellStyle = headerStyle;
            sheet.Range["D13:D15"].ColumnWidth = 34;
            sheet.Range["D13:D15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["E13:E15"].Merge();
            sheet.Range["E13:E15"].Text = "LUỒNG TIỀN";
            sheet.Range["E13:E15"].CellStyle = headerStyle;
            sheet.Range["E13:E15"].ColumnWidth = 34;
            sheet.Range["E13:E15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["F13:F15"].Merge();
            sheet.Range["F13:F15"].Text = "Code";
            sheet.Range["F13:F15"].CellStyle = headerStyle;
            sheet.Range["F13:F15"].ColumnWidth = 8;
            sheet.Range["F13:F15"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["G13:G15"].Merge();
            sheet.Range["G13:G15"].Text = "Xem bảng ngắn";
            sheet.Range["G13:G15"].CellStyle = headerStyle;
            sheet.Range["G13:G15"].WrapText = true;
            sheet.Range["G13:G15"].ColumnWidth = 12;
            sheet.Range["G13:G15"].HorizontalAlignment = ExcelHAlign.HAlignCenter;

            sheet.Range["H13:H15"].Merge();
            sheet.Range["H13:H15"].Text = "Cấn trừ nội bộ";
            sheet.Range["H13:H15"].CellStyle = headerStyle;
            sheet.Range["H13:H15"].WrapText = true;
            sheet.Range["H13:H15"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["H13:H15"].ColumnWidth = 9;

            sheet.Range["I13:I15"].Merge();
            sheet.Range["I13:I15"].Text = "TỔNG CỘNG";
            sheet.Range["I13:I15"].CellStyle = headerStyle;
            sheet.Range["I13:I15"].WrapText = true;
            sheet.Range["I13:I15"].ColumnWidth = 21;
            sheet.Range["I13:I15"].HorizontalAlignment = ExcelHAlign.HAlignCenter;

            var beginRow = 13;
            var isUsingCaption = true;
            var hasComment = false;
            var columnMaps = new List<XlsxWriterColumn>();
            columnMaps.AddRange(configColumnOfDetails.Where(x => x.IsRenderColumn != true));

            var columnMapsOfTotal = configColumnOfTotal.OrderBy(x => x.ColumnIndex).ToList();
            //Build Cột Tổng năm T-1 đến T+3
            var sumYearColumn = configColumnOfDetails.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var fromPeriodDate = new DateTime(beginYear, 1, 1);
            var toPeriodDate = new DateTime(endYear, 12, 31);
            var yearOfRanges = DateTimeHelper.YearOfRanges(fromPeriodDate, toPeriodDate);
            int index = 1;
            var maxColumnIndex = columnMaps.Count();
            yearOfRanges.ForEach(year =>
            {
                maxColumnIndex++;
                var columnHeader = (XlsxWriterColumn)sumYearColumn.Clone();
                columnHeader.ColumnName = $"TONG_N{index}";
                columnHeader.ColumnCaption = $"TỔNG {year}";
                columnHeader.DataPropertyName = $"TONG_N{index}";
                columnHeader.ColumnIndex = maxColumnIndex;
                columnMaps.Add(columnHeader);
                index++;

                //Header Tổng các năm
                var cell = sheet.Range[beginRow, columnHeader.ColumnIndex, beginRow + 2, columnHeader.ColumnIndex];
                cell.Merge();
                cell.Text = columnHeader.ColumnCaption;
                cell.ColumnWidth = columnHeader.ColumnWidth ?? 12;
                cell.CreateDefaultStyle();
                cell.CellStyle.Color = Color.FromArgb(146, 205, 220);
                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                cell.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            });
            //Build số liệu thực tế và kế hoạch
            var dataOfMonth = configColumnOfDetails.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            index = 0;
            int oldYear = 0;
            int yearColorIndex = 0;
            int firstMthOfYearIndex = 0;
            var khtcCapIndex = maxColumnIndex + 1;

            var listColorOfYear = new List<Color>()
            {
                Color.FromArgb(253,233,217),
                Color.FromArgb(204,192,218),
                Color.FromArgb(146,205,220),
                Color.FromArgb(159, 208, 150),
                Color.FromArgb(255, 153, 255),
                Color.FromArgb(255,192,0)
            };
            var styleColor = Color.White;
            monthOfRanges.ForEach(mth =>
            {
                maxColumnIndex++;
                var columnHeader = (XlsxWriterColumn)sumYearColumn.Clone();
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    firstMthOfYearIndex = maxColumnIndex;
                    index++;
                    styleColor = listColorOfYear[yearColorIndex];
                    var yearCell = sheet.Range[beginRow, firstMthOfYearIndex, beginRow, firstMthOfYearIndex + 11];
                    yearCell.Merge();
                    yearCell.Text = mth.Year.ToString();
                    yearCell.CreateDefaultStyle();
                    yearCell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    yearCell.CellStyle.Color = styleColor;
                    yearCell.CellStyle.Font.Bold = true;
                    yearColorIndex++;
                }
                var mthOfYear = new DateTime(mth.Year, mth.Month, 1);
                columnHeader.ColumnName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnCaption = "T" + mthOfYear.ToString("MM/yy");
                columnHeader.DataPropertyName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnIndex = maxColumnIndex;
                columnMaps.Add(columnHeader);
                //Header Tháng dữ liệu
                var mthCell = sheet.Range[beginRow + 1, columnHeader.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnHeader.ColumnCaption;
                mthCell.ColumnWidth = columnHeader.ColumnWidth ?? 12;
                mthCell.CellStyle.Font.Color = ExcelKnownColors.Black;
                mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                mthCell.CellStyle.Color = styleColor;
                //Header Thực tế/Kế Hoạch
                var cell = sheet.Range[beginRow + 2, columnHeader.ColumnIndex];
                cell.ColumnWidth = columnHeader.ColumnWidth ?? 12;
                cell.CreateDefaultStyle();
                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                cell.CellStyle.Color = styleColor;
                if (mthOfYear < reportDate)
                {
                    cell.Value = "Thực tế";
                }
                else
                {
                    cell.Value = "Kế hoạch";
                }
            });

            maxColumnIndex++;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Merge();
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Text = "SO SÁNH";
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].CreateDefaultStyle();
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].CellStyle.Font.Bold = true;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, maxColumnIndex, beginRow, maxColumnIndex + 3].Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, maxColumnIndex, beginRow + 2, maxColumnIndex + 3].CellStyle.Color = listColorOfYear.LastOrDefault();
            //Build Head So sánh
            var columnKhMoi = (XlsxWriterColumn)sumYearColumn.Clone();
            columnKhMoi.ColumnName = $"KH_MOI";
            columnKhMoi.ColumnCaption = $"KH mới";
            columnKhMoi.DataPropertyName = $"KH_MOI";
            columnKhMoi.ColumnIndex = maxColumnIndex;
            columnMaps.Add(columnKhMoi);

            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].CreateDefaultStyle();
            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].Text = columnKhMoi.ColumnCaption;
            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].ColumnWidth = columnKhMoi.ColumnWidth ?? 12;
            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].CellStyle.Font.Color = ExcelKnownColors.Black;
            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].CellStyle.Font.Bold = true;
            sheet.Range[beginRow + 1, columnKhMoi.ColumnIndex].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            maxColumnIndex++;
            var columnKhCu = (XlsxWriterColumn)sumYearColumn.Clone();
            columnKhCu.ColumnName = $"KH_CU";
            columnKhCu.ColumnCaption = $"KH cũ";
            columnKhCu.DataPropertyName = $"KH_CU";
            columnKhCu.ColumnIndex = maxColumnIndex;
            columnMaps.Add(columnKhCu);

            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].CreateDefaultStyle();
            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].Text = columnKhCu.ColumnCaption;
            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].ColumnWidth = columnKhCu.ColumnWidth ?? 12;
            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].CellStyle.Font.Color = ExcelKnownColors.Black;
            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].CellStyle.Font.Bold = true;
            sheet.Range[beginRow + 1, columnKhCu.ColumnIndex].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            maxColumnIndex++;
            var columnCL = (XlsxWriterColumn)sumYearColumn.Clone();
            columnCL.ColumnName = $"CHENH_LECH";
            columnCL.ColumnCaption = $"Chênh lệch";
            columnCL.DataPropertyName = $"CHENH_LECH";
            columnCL.ColumnIndex = maxColumnIndex;
            columnMaps.Add(columnCL);

            sheet.Range[beginRow + 1, columnCL.ColumnIndex].CreateDefaultStyle();
            sheet.Range[beginRow + 1, columnCL.ColumnIndex].Text = columnCL.ColumnCaption;
            sheet.Range[beginRow + 1, columnCL.ColumnIndex].ColumnWidth = columnCL.ColumnWidth ?? 12;
            sheet.Range[beginRow + 1, columnCL.ColumnIndex].CellStyle.Font.Color = ExcelKnownColors.Black;
            sheet.Range[beginRow + 1, columnCL.ColumnIndex].CellStyle.Font.Bold = true;
            sheet.Range[beginRow + 1, columnCL.ColumnIndex].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;


            maxColumnIndex++;
            var columnNN = (XlsxWriterColumn)sumYearColumn.Clone();
            columnNN.ColumnName = $"NGUYEN_NHAN";
            columnNN.ColumnCaption = $"Nguyên Nhân (giải thích cho các khoản tăng từ 5 tỷ trở  lên)";
            columnNN.DataPropertyName = $"NGUYEN_NHAN";
            columnNN.ColumnWidth = 60;
            columnNN.ColumnIndex = maxColumnIndex;
            columnMaps.Add(columnNN);

            sheet.Range[beginRow + 1, columnNN.ColumnIndex].CreateDefaultStyle();
            sheet.Range[beginRow + 1, columnNN.ColumnIndex].Text = columnNN.ColumnCaption;
            sheet.Range[beginRow + 1, columnNN.ColumnIndex].ColumnWidth = columnNN.ColumnWidth ?? 12;
            sheet.Range[beginRow + 1, columnNN.ColumnIndex].CellStyle.Font.Color = ExcelKnownColors.Black;
            sheet.Range[beginRow + 1, columnNN.ColumnIndex].CellStyle.Font.Bold = true;
            sheet.Range[beginRow + 1, columnNN.ColumnIndex].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            sheet.Range[beginRow, 1, beginRow + 2, columnNN.ColumnIndex].Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, 1, beginRow + 2, columnNN.ColumnIndex].Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, 1, beginRow + 2, columnNN.ColumnIndex].Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range[beginRow, 1, beginRow + 2, columnNN.ColumnIndex].Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            #endregion Create Sheet Header

            var columnCells = columnMaps.ToDictionary(x => x.ColumnName, x => x.ColumnIndex);
            var rowIndex = beginRow = beginRow + 2;
            foreach (DataRow dr in dataOfTotal.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
                var indexColumn = columnCells["LUONG_TIEN"];
                sheet.Range[rowIndex, indexColumn].CellStyle.Font.Bold = true;
            }
            foreach (DataRow dr in dataOfDetail.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
                var level = Convert.ToInt32(dr["LEVEL"]);
                switch (level)
                {
                    case 2:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(221, 217, 217);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                    case 3:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(218, 238, 238);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                    case 4:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(15, 36, 62);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Color = ExcelKnownColors.White;
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                };
            }
        }

        public void BuildSheet_R4CompareTTKH(IWorkbook workbook, DataTable dataOfTotal, DataTable dataOfDetail, DateTime reportDate, int beginYear, int endYear)
        {
            var writerConfigOfTotal = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == "R4_CompareTTKHTotal");
            var writerConfigOfDetail = _menoryCacheManager.GetXlsxWriterConfigs().FirstOrDefault(x => x.Type == "R4_CompareTTKH");
            var configColumnOfTotal = writerConfigOfTotal?.XlsxWriterColumns?.ToList();
            var configColumnOfDetails = writerConfigOfDetail.XlsxWriterColumns.ToList();

            var sheet = workbook.Worksheets.Create("4_So sanh TT_KH");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColorRGB = Color.FromArgb(210, 61, 52);
            sheet.IsGridLinesVisible = false;

            sheet.Range["C1"].Text = "Công ty CP Vincom Retail";
            sheet.Range["C1"].CellStyle.Font.Size = 14;
            sheet.Range["C1"].CellStyle.Font.RGBColor = Color.FromArgb(210, 61, 52);
            sheet.Range["C1"].CellStyle.Font.Bold = true;

            sheet.Range["C2"].Text = "SO SÁNH KẾ HOẠCH THỰC TẾ";
            sheet.Range["C2"].CellStyle.Font.Size = 12;
            sheet.Range["C2"].CellStyle.Font.RGBColor = Color.FromArgb(210, 61, 52);
            sheet.Range["C2"].CellStyle.Font.Bold = true;

            sheet.Range["C3"].Text = "KẾ HOẠCH THÁNG";
            sheet.Range["C3"].CellStyle.Font.Size = 11;
            sheet.Range["C3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["C3"].CellStyle.Font.Bold = true;

            sheet.Range["I3"].Text = "T" + reportDate.ToString("MM/yy");
            sheet.Range["I3"].CellStyle.Font.Size = 11;
            sheet.Range["I3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["I3"].CellStyle.Font.Bold = true;
            sheet.Range["I3"].CellStyle.Color = Color.Yellow;
            sheet.Range["I3"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I3"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I3"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["I3"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;


            sheet.Range["E6"].Text = "Checking số dư";
            sheet.Range["E7"].Text = "Checking tiền biến động";

            var beginRow = 4;
            var isUsingCaption = true;
            var hasComment = false;

            var columnMapsOfTotal = configColumnOfTotal.OrderBy(x => x.ColumnIndex).ToList();
            var columnMapsOfDetail = configColumnOfDetails.OrderBy(x => x.ColumnIndex).ToList();
            var columnCells = columnMapsOfDetail.ToDictionary(x => x.ColumnName, x => x.ColumnIndex);
            //Defining header style
            IStyle headerStyle = workbook.Styles.Add("R4_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(217, 217, 217);
            headerStyle.Font.Bold = true;
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

            //Create Sheet Header
            #region Create Sheet Header
            sheet.Range["A8:A9"].Merge();
            sheet.Range["A8:A9"].Text = "Level";
            sheet.Range["A8:A9"].CellStyle = headerStyle;
            sheet.Range["A8:A9"].ColumnWidth = 8;

            sheet.Range["B8:B9"].Merge();
            sheet.Range["B8:B9"].Text = "Tên Level 4";
            sheet.Range["B8:B9"].CellStyle = headerStyle;
            sheet.Range["B8:B9"].ColumnWidth = 22;

            sheet.Range["C8:C9"].Merge();
            sheet.Range["C8:C9"].Text = "Tên Level 3";
            sheet.Range["C8:C9"].CellStyle = headerStyle;
            sheet.Range["C8:C9"].ColumnWidth = 34;

            sheet.Range["D8:D9"].Merge();
            sheet.Range["D8:D9"].Text = "Tên Level 2";
            sheet.Range["D8:D9"].CellStyle = headerStyle;
            sheet.Range["D8:D9"].ColumnWidth = 34;

            sheet.Range["E8:E9"].Merge();
            sheet.Range["E8:E9"].Text = "LUỒNG TIỀN";
            sheet.Range["E8:E9"].CellStyle = headerStyle;
            sheet.Range["E8:E9"].ColumnWidth = 34;

            sheet.Range["F8:F9"].Merge();
            sheet.Range["F8:F9"].Text = "Code";
            sheet.Range["F8:F9"].CellStyle = headerStyle;
            sheet.Range["F8:F9"].ColumnWidth = 8;

            sheet.Range["G8:G9"].Merge();
            sheet.Range["G8:G9"].Text = "Cấn trừ nội bộ";
            sheet.Range["G8:G9"].CellStyle = headerStyle;
            sheet.Range["G8:G9"].WrapText = true;
            sheet.Range["G8:G9"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["G8:G9"].ColumnWidth = 9;

            sheet.Range["H8:H9"].Merge();
            sheet.Range["H8:H9"].Text = "Xem bảng ngắn";
            sheet.Range["H8:H9"].CellStyle = headerStyle;
            sheet.Range["H8:H9"].WrapText = true;
            sheet.Range["H8:H9"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
            sheet.Range["H8:H9"].ColumnWidth = 12;

            sheet.Range["I8:L8"].Merge();
            sheet.Range["I8:L8"].Text = reportDate.AddMonths(-1).ToString("yyyyMM");
            sheet.Range["I8:L8"].CellStyle = headerStyle;
            sheet.Range["I8:L8"].ColumnWidth = 50;

            sheet.Range["I9"].Text = "Thực tế";
            sheet.Range["I9"].CellStyle = headerStyle;
            sheet.Range["I9"].ColumnWidth = 21;

            sheet.Range["J9"].Text = "Kế hoạch";
            sheet.Range["J9"].CellStyle = headerStyle;
            sheet.Range["J9"].ColumnWidth = 21;

            sheet.Range["K9"].Text = "Chênh lệch";
            sheet.Range["K9"].CellStyle = headerStyle;
            sheet.Range["K9"].ColumnWidth = 21;

            sheet.Range["L9"].Text = "Giải thích (cho những khoản biến động lớn hơn 5 tỷ)";
            sheet.Range["L9"].CellStyle = headerStyle;
            sheet.Range["L9"].ColumnWidth = 50;
            #endregion Create Sheet Header

            var rowIndex = 9;
            var maxColumnIndex = columnMapsOfDetail.Count();
            foreach (DataRow dr in dataOfTotal.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMapsOfTotal, beginRow, ref rowIndex);
                var indexColumn = columnCells["LUONG_TIEN"];
                sheet.Range[rowIndex, indexColumn].CellStyle.Font.Bold = true;
            }
            foreach (DataRow dr in dataOfDetail.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMapsOfDetail, beginRow, ref rowIndex);
                var level = Convert.ToInt32(dr["LEVEL"]);
                switch (level)
                {
                    case 2:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(221, 217, 217);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                    case 3:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(218, 238, 238);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                    case 4:
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Color = Color.FromArgb(15, 36, 62);
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Color = ExcelKnownColors.White;
                        sheet.Range[rowIndex, 1, rowIndex, maxColumnIndex].CellStyle.Font.Bold = true;
                        break;
                };
            }
        }

        public void BuildSheet_R5Balance(IWorkbook workbook, DataTable dataTable, DateTime reportDate, int beginYear, int endYear)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .FirstOrDefault(x => x.Type == "R5_Balance");

            var configColumns = writerConfig.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("5_So du");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColor = ExcelKnownColors.Yellow;
            sheet.IsGridLinesVisible = false;

            sheet.Range["A1"].Text = "SỐ LIỆU THỰC TẾ THEO BÁO CÁO TÀI CHÍNH";
            sheet.Range["A1"].CellStyle.Font.Size = 13;
            sheet.Range["A1"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["A1"].CellStyle.Font.Bold = true;

            var beginRow = 4;
            var isUsingCaption = true;
            var hasComment = false;
            var columnCells = new Dictionary<string, int>();
            var columnMaps = new List<XlsxWriterColumn>();
            columnMaps.AddRange(configColumns.Where(x => x.IsRenderColumn != true));

            //Build số liệu thực tế và kế hoạch
            var dataOfMonth = configColumns.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            var fromPeriodDate = new DateTime(beginYear, 1, 1);
            var toPeriodDate = new DateTime(endYear, 12, 31);
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            var maxRows = columnMaps.Count();
            var index = 0;
            var oldYear = 0;
            monthOfRanges.ForEach(mth =>
            {
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    index++;
                }
                var mthOfYear = new DateTime(mth.Year, mth.Month, 1);
                var columnHeader = (XlsxWriterColumn)dataOfMonth.Clone();
                columnHeader.ColumnName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnCaption = "T" + mthOfYear.ToString("MM/yy");
                columnHeader.DataPropertyName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnIndex = ++maxRows;
                columnMaps.Add(columnHeader);
                var cell = sheet.Range[beginRow - 1, columnHeader.ColumnIndex];
                if (mthOfYear < reportDate)
                    cell.Value = "Thực tế";
                else
                    cell.Value = "Kế hoạch";

                cell.CreateDefaultStyle();
                cell.CellStyle.Color = Color.FromArgb(224, 224, 224);
                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            });
            columnMaps = columnMaps.OrderBy(x => x.ColumnIndex).ToList();
            //Defining header style
            IStyle headerStyle = workbook.Styles.Add("R5_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(224, 224, 224);
            headerStyle.Font.Bold = true;
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            //Defining header style
            IStyle headerStyle2 = workbook.Styles.Add("R5_HeaderStyle2");
            headerStyle2.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle2.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle2.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle2.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle2.Color = Color.FromArgb(196, 215, 155);
            headerStyle2.Font.Bold = true;
            headerStyle2.HorizontalAlignment = ExcelHAlign.HAlignLeft;
            headerStyle2.VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.CreateHeaderRow(columnMaps, beginRow, out columnCells, isUsingCaption, hasComment, headerStyle);
            var rowIndex = beginRow + 1;
            sheet.Range[rowIndex - 1, 1, rowIndex, 2].CellStyle = null;
            sheet.Range[rowIndex, 1].Text = "Số liệu theo BCTC";
            sheet.Range[rowIndex, 2].Text = "Code";
            sheet.Range[rowIndex, 1, rowIndex, maxRows].CellStyle = headerStyle2;
            foreach (DataRow dr in dataTable.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
            }
        }

        public void BuildSheet_R6Data(IWorkbook workbook, DataTable dataOfTotal, DataTable dataOfDetail, DateTime reportDate, int beginYear, int endYear)
        {
            var totalConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                 .FirstOrDefault(x => x.Type == "R6_DataTotal");
            var detailConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .FirstOrDefault(x => x.Type == "R6_Data");

            var totalColumns = totalConfig.XlsxWriterColumns.ToList();
            var detailColumns = detailConfig.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("6_Data");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColor = ExcelKnownColors.Yellow;
            sheet.IsGridLinesVisible = false;

            sheet.Range["A2:E2"].Merge();
            sheet.Range["A2:E2"].RowHeight = 30;
            sheet.Range["A2:E2"].Text = "Công ty CP Vincom Retail";
            sheet.Range["A2:E2"].CellStyle.Font.Size = 13;
            sheet.Range["A2:E2"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["A2:E2"].CellStyle.Font.Bold = true;
            sheet.Range["A2:E2"].CellStyle.Color = Color.FromArgb(224, 224, 224);
            sheet.Range["A2:E2"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["A2:E2"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["A2:E2"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["A2:E2"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            sheet.Range["A2:E2"].CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["A3"].Text = "KẾ HOẠCH THÁNG";
            sheet.Range["A3"].CellStyle.Font.Size = 11;
            sheet.Range["A3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["A3"].CellStyle.Font.Bold = true;

            sheet.Range["D3"].Text = reportDate.ToString("yyyyMM");
            sheet.Range["D3"].CellStyle.Font.Size = 11;
            sheet.Range["D3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["D3"].CellStyle.Color = Color.Yellow;
            sheet.Range["D3"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["D3"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["D3"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["D3"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Dotted;


            sheet.Range["E3"].Text = "T" + reportDate.ToString("MM/yy");
            sheet.Range["E3"].CellStyle.Font.Size = 11;
            sheet.Range["E3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["E3"].CellStyle.Color = Color.Yellow;
            sheet.Range["E3"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E3"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E3"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E3"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Dotted;

            sheet.Range["A4"].Text = "Thuộc khối nội bộ";
            sheet.Range["A4"].CellStyle.Font.Size = 10;

            sheet.Range["E4"].Text = "VR";
            sheet.Range["E4"].CellStyle.Font.Size = 10;
            sheet.Range["E4"].CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E4"].CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E4"].CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Dotted;
            sheet.Range["E4"].CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Dotted;

            var beginRow = 6;
            var isUsingCaption = true;
            var hasComment = false;
            var columnCells = new Dictionary<string, int>();
            var totalColumnMaps = new List<XlsxWriterColumn>();
            var detailColumnMaps = new List<XlsxWriterColumn>();
            totalColumnMaps.AddRange(totalColumns.Where(x => x.IsRenderColumn != true));
            detailColumnMaps.AddRange(detailColumns.Where(x => x.IsRenderColumn != true));
            var noBorderColumnIndex = totalColumnMaps.Count();
            //Build Cột Tổng năm T-1 đến T+3
            var sumYearColumn = totalColumns.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var sumYearColumnOfDetal = detailColumns.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var fromPeriodDate = new DateTime(beginYear, 1, 1);
            var toPeriodDate = new DateTime(endYear, 12, 31);
            var yearOfRanges = DateTimeHelper.YearOfRanges(fromPeriodDate, toPeriodDate);
            int index = 1;
            var maxRows = totalColumnMaps.Count();
            yearOfRanges.ForEach(year =>
            {
                var columnIndex = ++maxRows;
                var columnHeader = (XlsxWriterColumn)sumYearColumn.Clone();
                columnHeader.ColumnName = $"TONG_N{index}";
                columnHeader.ColumnCaption = $"Tổng {year}";
                columnHeader.DataPropertyName = $"TONG_N{index}";
                columnHeader.ColumnIndex = columnIndex;
                totalColumnMaps.Add(columnHeader);

                var columnHeader2 = (XlsxWriterColumn)sumYearColumnOfDetal.Clone();
                columnHeader2.ColumnName = $"TONG_N{index}";
                columnHeader2.ColumnCaption = $"Tổng {year}";
                columnHeader2.DataPropertyName = $"TONG_N{index}";
                columnHeader2.ColumnIndex = columnIndex;
                detailColumnMaps.Add(columnHeader2);
                index++;

                var cell = sheet.Range[beginRow - 1, columnHeader.ColumnIndex, beginRow, columnHeader.ColumnIndex];
                cell.CreateDefaultStyle();
                cell.CellStyle.Color = Color.FromArgb(224, 224, 224);
                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                cell.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
                cell.Merge();
                cell.Text = columnHeader.ColumnCaption;
            });

            //Build số liệu thực tế và kế hoạch
            var dataOfMonth = detailColumns.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            index = 0;
            int oldYear = 0;
            var khtcCapIndex = maxRows + 1;
            monthOfRanges.ForEach(mth =>
            {
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    index++;
                }

                var mthOfYear = new DateTime(mth.Year, mth.Month, 1);
                var columnHeader = (XlsxWriterColumn)sumYearColumn.Clone();
                columnHeader.ColumnName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnCaption = "T" + mthOfYear.ToString("MM/yy");
                columnHeader.DataPropertyName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnIndex = ++maxRows;
                totalColumnMaps.Add(columnHeader);
                detailColumnMaps.Add(columnHeader);

                var cell = sheet.Range[beginRow - 1, columnHeader.ColumnIndex];
                cell.CreateDefaultStyle();

                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                if (mthOfYear < reportDate)
                {
                    cell.Value = "Thực tế";
                    cell.CellStyle.ColorIndex = ExcelKnownColors.Yellow;
                }
                else
                {
                    cell.CellStyle.Color = Color.FromArgb(224, 224, 224);
                    cell.Value = "Kế hoạch";
                }
            });
            totalColumnMaps = totalColumnMaps.OrderBy(x => x.ColumnIndex).ToList();
            detailColumnMaps = detailColumnMaps.OrderBy(x => x.ColumnIndex).ToList();
            IStyle dfHeaderStyle = workbook.Styles.Add("R6_EmptyStyle");
            //Defining header style
            IStyle headerStyle = workbook.Styles.Add("R6_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(217, 217, 217);
            headerStyle.Font.Bold = true;
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.CreateHeaderRow(totalColumnMaps, beginRow, out columnCells, isUsingCaption, hasComment, headerStyle);
            var rowIndex = beginRow++;
            foreach (DataRow dr in dataOfTotal.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, totalColumnMaps, beginRow, ref rowIndex);
            }
            sheet.Range[beginRow - 1, 1, rowIndex, noBorderColumnIndex].CellStyle = dfHeaderStyle;
            rowIndex = rowIndex + 1;
            sheet.Range[rowIndex, 1].Text = "Đơn vị tính";
            sheet.Range[rowIndex, 2].Text = "Đồng";
            sheet.Range[rowIndex, 1, rowIndex, 2].CellStyle.Font.RGBColor = Color.FromArgb(58, 122, 192);
            sheet.Range[rowIndex, 1, rowIndex, 2].CellStyle.Font.Bold = true;
            beginRow = rowIndex + 1;
            sheet.CreateHeaderRow(detailColumnMaps, beginRow, out columnCells, isUsingCaption, hasComment, headerStyle);
            rowIndex = beginRow++;
            sheet.Range[rowIndex, 1, rowIndex, detailColumnMaps.Count()].RowHeight = 20;
            foreach (DataRow dr in dataOfDetail.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, detailColumnMaps, beginRow, ref rowIndex);
            }
        }

        public void BuildSheet_R7TMNB(IWorkbook workbook, DataTable dataTable, DateTime reportDate, int beginYear, int endYear)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .FirstOrDefault(x => x.Type == "R7_TMNB");

            var configColumns = writerConfig.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("7_TMNB");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColor = ExcelKnownColors.Yellow;
            sheet.IsGridLinesVisible = false;

            sheet.Range["A1"].Text = "CHI TIẾT THU CHI NỘI BỘ THEO MÃ DÒNG TIỀN VÀ MÃ CÔNG TY NỘI BỘ";
            sheet.Range["A1"].CellStyle.Font.Size = 13;
            sheet.Range["A1"].CellStyle.Font.Color = ExcelKnownColors.Red;
            sheet.Range["A1"].CellStyle.Font.Bold = true;

            var beginRow = 4;
            var isUsingCaption = true;
            var hasComment = false;
            var columnCells = new Dictionary<string, int>();
            var columnMaps = new List<XlsxWriterColumn>();
            columnMaps.AddRange(configColumns.Where(x => x.IsRenderColumn != true));
            //Build Cột Tổng năm T-1 đến T+3
            var sumYearColumn = configColumns.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var fromPeriodDate = new DateTime(beginYear, 1, 1);
            var toPeriodDate = new DateTime(endYear, 12, 31);
            var yearOfRanges = DateTimeHelper.YearOfRanges(fromPeriodDate, toPeriodDate);
            int index = 1;
            var maxRows = columnMaps.Count();
            yearOfRanges.ForEach(year =>
            {
                var columnHeader = (XlsxWriterColumn)sumYearColumn.Clone();
                columnHeader.ColumnName = $"TONG_N{index}";
                columnHeader.ColumnCaption = $"Tổng {year}";
                columnHeader.DataPropertyName = $"TONG_N{index}";
                columnHeader.ColumnIndex = ++maxRows;
                columnMaps.Add(columnHeader);
                index++;
            });
            //Build số liệu thực tế và kế hoạch
            var dataOfMonth = configColumns.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            index = 0;
            int oldYear = 0;
            var khtcCapIndex = maxRows + 1;
            monthOfRanges.ForEach(mth =>
            {
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    index++;
                }
                var mthOfYear = new DateTime(mth.Year, mth.Month, 1);
                var columnHeader = (XlsxWriterColumn)dataOfMonth.Clone();
                columnHeader.ColumnName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnCaption = "T" + mthOfYear.ToString("MM/yy");
                columnHeader.DataPropertyName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnIndex = ++maxRows;
                columnMaps.Add(columnHeader);
                var cell = sheet.Range[beginRow - 1, columnHeader.ColumnIndex];
                if (mthOfYear < reportDate)
                    cell.Value = "Thực tế";
                else
                    cell.Value = "Kế hoạch";

                cell.CreateDefaultStyle();
                cell.CellStyle.Color = Color.FromArgb(224, 224, 224);
                cell.CellStyle.Font.Color = ExcelKnownColors.Black;
                cell.CellStyle.Font.Bold = true;
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            });
            columnMaps = columnMaps.OrderBy(x => x.ColumnIndex).ToList();

            //Defining header style
            IStyle headerStyle = workbook.Styles.Add("R7_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(79, 129, 189);
            headerStyle.Font.Color = ExcelKnownColors.White;
            headerStyle.Font.Bold = true;
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.CreateHeaderRow(columnMaps, beginRow, out columnCells, isUsingCaption, hasComment, headerStyle);
            var rowIndex = beginRow++;
            foreach (DataRow dr in dataTable.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
            }
        }

        public DataTable BuildDataOfSheet(string storedProcedureName, DynamicParameters spParams)
        {
            var ds = new DataSet();
            var results = _externalUnitOfWork.Connection.ExecuteReader(storedProcedureName, spParams, commandTimeout: 999999, commandType: CommandType.StoredProcedure);
            int readIndex = 0;
            do
            {
                DataTable dt = new DataTable();
                dt.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dt.Load(results);
                ds.Tables.Add(dt);
                readIndex++;
            } while (!results.IsClosed);
            return ds.Tables[0];
        }

        public async Task<IPagedResult<FinancialPlanExportHistoryDto>> FilterAsync(PagingDto pagingDto, FinancialPlanExportHistoryFilterDto filterDto)
        {
            var query = _historyRepository.Query();
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
            if (!filterDto.Status.IsNullOrWhiteSpace())
                query = query.Where(x => x.Status == filterDto.Status);
            else
                query = query.Where(x => x.Status != FinancialPlanExportStatus.Canceled.ToString());
            if (filterDto.ReportDate.HasValue)
                query = query.Where(x => x.ReportDate.Date == filterDto.ReportDate.Value.Date);
            if (filterDto.FromDate.HasValue)
                query = query.Where(x => filterDto.FromDate.Value <= x.CreatedAt.Value);
            if (filterDto.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt.Value <= filterDto.ToDate.Value);

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.CreatedAt)
                                   .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                   .Include(x => x.UserCreated)
                                   .Include(x => x.UserConfirmed)
                                   .Include(x => x.UserApproved)
                                   .ToArrayAsync();
            var result = new PagedResult<FinancialPlanExportHistoryDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<FinancialPlanExportHistoryDto[]>(items),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<bool> RefuseAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != FinancialPlanExportStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = FinancialPlanExportStatus.Expired.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _historyRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;
            string notifyMsg = $"File KHTC phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã từ chối. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportFinancialPlan),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportFinancialPlan)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportFinancialPlan,
                RefSearchKey = template.Version
            }));
            BackgroundJob.Enqueue(() => PushChangeDWHStatus(template.Id, template.Status));
            _logger.LogInformation("End: ConfirmAsync");
            return isSuccess;
        }

        public async Task PushChangeDWHStatus(Guid historyId, string status)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == historyId).FirstOrDefaultAsync();
            if (template == null)
                return;

            var queryKeyParams = new DynamicParameters();
            queryKeyParams.Add("executionKey", template.ExecutionKey, DbType.String);
            queryKeyParams.Add("status", status, DbType.String);

            await _externalUnitOfWork.Connection.ExecuteAsync(
                "[dbo].[usp_Khtc_UpdateStatus]",
                queryKeyParams,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ApproveAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != FinancialPlanExportStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _historyRepository.Query(x => x.ReportDate == template.ReportDate
                                                && x.Status == FinancialPlanExportStatus.InEffect.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => FinancialPlanExportStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    template.Status = FinancialPlanExportStatus.InEffect.ToString();
                    template.ApprovedAt = DateTime.UtcNow;
                    template.ApprovedBy = _currentSession.UserId;
                    await _historyRepository.UpdateAsync(template);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    await transaction.CommitAsync();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            string notifyMsg = $"File KHTC phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã phê duyệt. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportFinancialPlan),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportFinancialPlan)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportFinancialPlan,
                RefSearchKey = template.Version
            }));
            BackgroundJob.Enqueue(() => PushChangeDWHStatus(template.Id, template.Status));
            _logger.LogInformation("End: ConfirmAsync");
            return isSuccess;
        }

        public async Task<bool> CancelAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != FinancialPlanExportStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = FinancialPlanExportStatus.Canceled.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _historyRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;
            string notifyMsg = $"File KHTC phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã hủy bỏ. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportFinancialPlan),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportFinancialPlan)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportFinancialPlan,
                RefSearchKey = template.Version
            }));
            BackgroundJob.Enqueue(() => PushChangeDWHStatus(template.Id, template.Status));
            _logger.LogInformation("End: ConfirmAsync");
            return isSuccess;
        }

        public async Task<bool> ConfirmAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != FinancialPlanExportStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var dateNow = DateTime.UtcNow;
            var isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _historyRepository.Query(x => x.ReportDate == template.ReportDate
                                                && x.Status == TemplateUploadStatus.Confirmed.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => TemplateUploadStatus.Canceled.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    template.Status = FinancialPlanExportStatus.Confirmed.ToString();
                    template.ConfirmedAt = DateTime.UtcNow;
                    template.ConfirmedBy = _currentSession.UserId;
                    await _historyRepository.UpdateAsync(template);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    await transaction.CommitAsync();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: HandleCalculateShiftTime Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            string notifyMsg = $"File KHTC phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã xác nhận. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportFinancialPlan),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportFinancialPlan)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportFinancialPlan,
                RefSearchKey = template.Version
            }));
            BackgroundJob.Enqueue(() => PushChangeDWHStatus(template.Id, template.Status));
            _logger.LogInformation("End: ConfirmAsync");
            return isSuccess;
        }

        public async Task<FileDescription> DownloadAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DownloadTemplateAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var fileName = Path.Combine(_appSettings.TemplateFolderName, template.FileUrl);
            if (!File.Exists(fileName))
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                FileStream inputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                IWorkbook workbook = application.Workbooks.Open(inputStream, ExcelOpenType.Automatic);

                workbook.SaveAs(ms);
                ms.Position = 0;
                excelEngine.Dispose();
            }
            var fileResult = new FileDescription
            {
                ContentType = CommonConstants.XlsxContentType,
                Data = ms.ToArray(),
                FileName = fileName
            };
            _logger.LogInformation("End: ExportDataAsync");
            return fileResult;
        }
    }
}
