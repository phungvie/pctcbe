using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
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
    public class EstimateService : IEstimateService
    {
        private readonly IMapper _mapper;

        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IUnitOfWork<ExternalDbContext> _externalUnitOfWork;

        private readonly ILogger<EstimateService> _logger;

        private readonly IApiSession _currentSession;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly INotificationService _notificationService;

        private readonly INumberingService _numberingService;

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private IRepository<ConfigNumbering> _numberingRepository => _coreUnitOfWork.GetRepository<ConfigNumbering>();

        private IRepository<ShortAppUser> _appUserRepository => _coreUnitOfWork.GetRepository<ShortAppUser>();

        private IRepository<ReportPeriod> _reportPeriodRepository => _coreUnitOfWork.GetRepository<ReportPeriod>();

        private IRepository<EstimateExportHistory> _historyRepository => _coreUnitOfWork.GetRepository<EstimateExportHistory>();

        private static ConcurrentThreadLocker<string> _lockInstance = new ConcurrentThreadLocker<string>();

        public EstimateService(
           IUnitOfWork<CoreDbContext> coreUnitOfWork,
           IUnitOfWork<ExternalDbContext> externalUnitOfWork,
           IMapper mapper,
           IApiSession currentSession,
           INumberingService numberingService,
           INotificationService notificationService,
           IMenoryCacheManager menoryCacheManager,
           ILogger<EstimateService> logger)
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

        public async Task<FileDescription> ExportDataAsync(DateTime reportDate)
        {
            if (!_currentSession.UserId.HasValue)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var user = await _appUserRepository.FindByIdAsync(_currentSession.UserId);
            if (user == null)
                throw new BusinessException($"Object with id = {_currentSession.UserId} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var queryKeyParams = new DynamicParameters();
            queryKeyParams.Add("year", reportDate.Year, DbType.Int32);
            queryKeyParams.Add("month", reportDate.Month, DbType.Byte);
            queryKeyParams.Add("username", user.Username, DbType.String);

            var executionKey = await _externalUnitOfWork.Connection.QueryFirstAsync<string>(
                "[dbo].[usp_GroupEtl_Estimate]",
                queryKeyParams,
                commandType: CommandType.StoredProcedure);

            var queryDataParams = new DynamicParameters();
            queryDataParams.Add("executionKey", executionKey, DbType.String);



            // var dataOfSheetKhtc03Total = BuildDataOfSheet("[dbo].[usp_Khtc_3KhtcRieng_Total]", queryDataParams);
            // var dataOfSheetKhtc03Details = BuildDataOfSheet("[dbo].[usp_Khtc_3KhtcRieng_Detail]", queryDataParams);
            // var dataOfSheetKhtc04Total = BuildDataOfSheet("[dbo].[usp_Khtc_4SoSanhTtKh_Total]", queryDataParams);
            // var dataOfSheetKhtc04Details = BuildDataOfSheet("[dbo].[usp_Khtc_4SoSanhTtKh_Detail]", queryDataParams);
            var dataOfSheetB2KQKDDetails = BuildDataOfSheet("[dbo].[usp_Estimate_B2KQKD_Detail]", queryDataParams);
             var dataOfSheetB1KQKDTemplate = BuildDataOfSheet("[dbo].[usp_Estimate_B1KQKD_Template]", queryDataParams);
            // var dataOfSheetKhtc06Total = BuildDataOfSheet("[dbo].[usp_Khtc_6Data_Total]", queryDataParams);
            // var dataOfSheetKhtc06Details = BuildDataOfSheet("[dbo].[usp_Khtc_6Data_Detail]", queryDataParams);
            // var dataOfSheetKhtc07Details = BuildDataOfSheet("[dbo].[usp_Khtc_7Tmnb]", queryDataParams);

            var fileName = Path.Combine($"{FeatureName.ReportEstimate}-{SequentialGuid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var fullFilePath = Path.Combine(_appSettings.TemplateFolderName, fileName);
            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 10;

                // BuildSheet_R3KHTCSeparate(workbook, dataOfSheetKhtc03Total, dataOfSheetKhtc03Details, reportDate, beginYear, endYear);
                // BuildSheet_R4CompareTTKH(workbook, dataOfSheetKhtc04Total, dataOfSheetKhtc04Details, reportDate, beginYear, endYear);
                BuildSheet_B2_KQKD(workbook, dataOfSheetB2KQKDDetails, reportDate);
                BuildSheet_B1_KQKD(workbook, dataOfSheetB1KQKDTemplate, reportDate);
                // BuildSheet_R6Data(workbook, dataOfSheetKhtc06Total, dataOfSheetKhtc06Details, reportDate, beginYear, endYear);
                // BuildSheet_R7TMNB(workbook, dataOfSheetKhtc07Details, reportDate, beginYear, endYear);

                //Saving the workbook as stream
                FileStream stream = new FileStream(fullFilePath, FileMode.Create, FileAccess.ReadWrite);
                workbook.SaveAs(stream);
                workbook.SaveAs(ms);
                stream.Dispose();
            }
            var history = new EstimateExportHistory()
            {
                FileUrl = fileName,
                ReportDate = reportDate,

                Status = EstimateExportStatus.AwaitConfirmed.ToString(),
                ExecutionKey = executionKey,
                Version = ""
            };
            var isSuccess = false;
            string lockInstanceKey = $"GenerateNo_{FeatureName.ReportEstimate}_{reportDate.ToSecondsTimestamp()}";
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    history.Version = await GetVersion(lockInstanceKey, FeatureName.ReportEstimate, reportDate);
                    history.Name = $"{reportDate.Date.ToString("MM/yyyy")}_IERP_Ưóc_KQKD_v{history.Version}.xlsx";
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
    public void BuildSheet_B1_KQKD(IWorkbook workbook, DataTable dataTable, DateTime reportDate)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .FirstOrDefault(x => x.Type == "B1KQKD_Template");

            var configColumns = writerConfig.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("B1.KQKD");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColor = ExcelKnownColors.Yellow;
            sheet.IsGridLinesVisible = false;

            sheet.Range["A2:B2"].Merge();
            sheet.Range["A2:B2"].Text = "ƯỚC KẾT QUẢ KINH DOANH " + reportDate.ToString("yyyy");
            sheet.Range["A2:B2"].CellStyle.Font.Size = 11;
            sheet.Range["A2:B2"].CellStyle.Font.Bold = true;

            sheet.Range["A3:B3"].Merge();
            sheet.Range["A3:B3"].Text = "Ngày cập nhật dữ liệu:";
            sheet.Range["A3:B3"].CellStyle.Font.Size = 11;

            sheet.Range["C3"].Text =  reportDate.ToString("dd/MM/yyyy");
            sheet.Range["C3"].CellStyle.Font.Size = 11;

         
            //Create Sheet Header
            // #region Create Sheet Header
            //Defining header style

            IStyle headerStyle = workbook.Styles.Add("B1_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(142, 169, 219);
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment =  ExcelVAlign.VAlignCenter;
            sheet.Range["A4:A5"].Merge();
            sheet.Range["A4:A5"].Text = "STT";
            sheet.Range["A4:A5"].CellStyle = headerStyle;
            sheet.Range["A4:A5"].ColumnWidth = 10;
            headerStyle.Font.Bold = true;
            sheet.Range["A4:A5"].VerticalAlignment = ExcelVAlign.VAlignCenter;


            sheet.Range["B4:B5"].Merge();
            sheet.Range["B4:B5"].Text = "Chỉ tiêu (tỷ đồng)";
            sheet.Range["B4:B5"].CellStyle = headerStyle;
            sheet.Range["B4:B5"].ColumnWidth = 34;
            headerStyle.Font.Bold = true;
            sheet.Range["B4:B5"].VerticalAlignment = ExcelVAlign.VAlignCenter;
                        
            var beginRow = 4;
            var isUsingCaption = true;
            var hasComment = false;
            
            var columnMaps = new List<XlsxWriterColumn>();
            columnMaps.AddRange(configColumns.Where(x => x.IsRenderColumn != true));

            //Build số liệu KHNS và UKQKD
            
            
            var currentYear = DateTime.Now.Year;
            var fromPeriodDate = new DateTime(currentYear, 1, 1);
            var toPeriodDate = new DateTime(currentYear, 4, 30);
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            var sumYearColumnKHNS = configColumns.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var maxRows = columnMaps.Count();
            int firstMthOfYearIndex = 0;
            int index = 1;
            // KHNS
            maxRows++;
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].Merge();
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].Text = "KHNS " + reportDate.ToString("yyyy");
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CreateDefaultStyle();
            // sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CellStyle.Font.Bold = true;
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CellStyle = headerStyle;

            var columnYear = (XlsxWriterColumn)sumYearColumnKHNS.Clone();
            columnYear.ColumnName = $"TONG_NS";
            columnYear.ColumnCaption = $"Tổng";
            columnYear.DataPropertyName = $"TONG_NS";
            columnYear.ColumnIndex = maxRows;
            columnMaps.Add(columnYear);
            var yearCell = sheet.Range[beginRow + 1, columnYear.ColumnIndex];
            // yearCell.CreateDefaultStyle();
            yearCell.Text = columnYear.ColumnCaption;
            yearCell.ColumnWidth = columnYear.ColumnWidth ?? 12;
            // yearCell.CellStyle.Font.Bold = true;
            yearCell.CellStyle = headerStyle;
            var dataOfMonth = configColumns.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            
            monthOfRanges.ForEach(mth =>
            {
                maxRows++;
                var columnMonthKHNS = (XlsxWriterColumn)dataOfMonth.Clone();
                columnMonthKHNS.ColumnName = $"NS{index}_Q{mth.Month}";
                columnMonthKHNS.ColumnCaption = "Q" + mth.Month;
                columnMonthKHNS.DataPropertyName = $"NS{index}_Q{mth.Month}";
                columnMonthKHNS.ColumnIndex = maxRows;
                columnMaps.Add(columnMonthKHNS);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnMonthKHNS.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnMonthKHNS.ColumnCaption;
                mthCell.ColumnWidth = columnMonthKHNS.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
            });
            // UKQKD
            maxRows++;
            var maxRowsUKQKD  = maxRows -1;
            
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].Merge();
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].Text = "Cập nhật ước KQKD " + reportDate.ToString("yyyy");
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CreateDefaultStyle();
            // sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CellStyle.Font.Bold = true;
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].CellStyle = headerStyle;
            // sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].ColumnWidth = 40;
            sheet.Range[beginRow, maxRows, beginRow, maxRows + 4].VerticalAlignment = ExcelVAlign.VAlignCenter;

            index = 1;
            monthOfRanges.ForEach(mth =>
            {
                maxRowsUKQKD++;
                var columnMonthKQKD = (XlsxWriterColumn)dataOfMonth.Clone();
                columnMonthKQKD.ColumnName = $"KD{index}_Q{mth.Month}";
                columnMonthKQKD.ColumnCaption = "Q" + mth.Month;
                columnMonthKQKD.DataPropertyName = $"KD{index}_Q{mth.Month}";
                columnMonthKQKD.ColumnIndex = maxRowsUKQKD;
                columnMaps.Add(columnMonthKQKD);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnMonthKQKD.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnMonthKQKD.ColumnCaption;
                mthCell.ColumnWidth = columnMonthKQKD.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
            });
            maxRowsUKQKD++;
             var columnYearKD = (XlsxWriterColumn)sumYearColumnKHNS.Clone();
            columnYearKD.ColumnName = $"TONG_KD";
            columnYearKD.ColumnCaption = $"Tổng";
            columnYearKD.DataPropertyName = $"TONG_KD";
            columnYearKD.ColumnIndex = maxRowsUKQKD;
            columnMaps.Add(columnYearKD);
            var yearKDCell = sheet.Range[beginRow + 1, columnYearKD.ColumnIndex];
            yearKDCell.CreateDefaultStyle();
            yearKDCell.Text = columnYearKD.ColumnCaption;
            yearKDCell.ColumnWidth = columnYearKD.ColumnWidth ?? 12;
            yearKDCell.CellStyle = headerStyle;
            
            // so với KHNS
            
            var toDate = new DateTime(currentYear, 7, 30);
            var monthCNOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toDate);
            index = 1;
            //  columnMaps = columnMaps.OrderBy(x => x.ColumnIndex+1).ToList();
            var maxRowCapNhat = maxRowsUKQKD-1;
            monthCNOfRanges.ForEach(mth =>
            {
                maxRowCapNhat+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"NS_Q{index}_CAPNHAT";
                columnCapnhat.ColumnCaption = "+/-";
                columnCapnhat.DataPropertyName = $"NS_Q{index}_CAPNHAT";
                columnCapnhat.ColumnIndex = maxRowCapNhat;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index++;
            });  
            var maxRowPhanTram = maxRowsUKQKD;
            index = 1;
            monthCNOfRanges.ForEach(mth =>
            {
                maxRowPhanTram+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"NS_Q{index}_PHANTRAM";
                columnCapnhat.ColumnCaption = "%";
                columnCapnhat.DataPropertyName = $"NS_Q{index}_PHANTRAM";
                columnCapnhat.ColumnIndex = maxRowPhanTram;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index ++;
            });  

            // So sánh
            maxRowsUKQKD ++;
            var cellSosanh = sheet.Range[beginRow-1, maxRowsUKQKD, beginRow-1, maxRowsUKQKD + 13];
            cellSosanh.Merge();
            cellSosanh.Text = "So với KHNS";
            cellSosanh.CellStyle.Font.Bold = true;
            cellSosanh.CreateDefaultStyle();
            cellSosanh.CellStyle.Color = Color.FromArgb(255,255,0);
            cellSosanh.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            cellSosanh.VerticalAlignment =  ExcelVAlign.VAlignCenter;    
             
             // năm
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text = "Tổng cả năm";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q1";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
             sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q2";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q3";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
             maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q4";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Lũy kế 6 tháng";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Lũy kế 9 tháng";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            
            // so sánh với UKQKD
            var toDate_UKQKD = new DateTime(currentYear, 5, 31);
            var monthUKQKDOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toDate_UKQKD);
            var maxRowSS_UKQKD = maxRowsUKQKD;
            monthUKQKDOfRanges.ForEach(mth =>
            {
                maxRowSS_UKQKD+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"KD_Q{index}_CAPNHAT";
                columnCapnhat.ColumnCaption = "+/-";
                columnCapnhat.DataPropertyName = $"KD_Q{index}_CAPNHAT";
                columnCapnhat.ColumnIndex = maxRowSS_UKQKD;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index++;
            });  
            var maxRowPhanTram_UKQKD = maxRowsUKQKD+1;
            index = 1;
            monthUKQKDOfRanges.ForEach(mth =>
            {
                maxRowPhanTram_UKQKD+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"KD_Q{index}_PHANTRAM";
                columnCapnhat.ColumnCaption = "%";
                columnCapnhat.DataPropertyName = $"KD_Q{index}_PHANTRAM";
                columnCapnhat.ColumnIndex = maxRowPhanTram_UKQKD;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index ++;
            });  

            // #endregion Create Sheet Header
            // So sánh
            maxRowsUKQKD +=2;
            var cellSosanh_UKQKD = sheet.Range[beginRow-1, maxRowsUKQKD, beginRow-1, maxRowsUKQKD + 9];
            cellSosanh_UKQKD.Merge();
            cellSosanh_UKQKD.Text = "So với bản Ước KQKD gần nhất";
            cellSosanh_UKQKD.CellStyle.Font.Bold = true;
            cellSosanh_UKQKD.CreateDefaultStyle();
            cellSosanh_UKQKD.CellStyle.Color = Color.FromArgb(255,192,0);
            cellSosanh_UKQKD.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            cellSosanh_UKQKD.VerticalAlignment =  ExcelVAlign.VAlignCenter;    
             
             // năm
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text = "Tổng cả năm";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q1";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
             sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q2";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q3";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
             maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q4";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            // so sánh với cùng kỳ
            var maxRowSS_CK = maxRowsUKQKD;
            monthUKQKDOfRanges.ForEach(mth =>
            {
                maxRowSS_CK+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"KY_Q{index}_CAPNHAT";
                columnCapnhat.ColumnCaption = "+/-";
                columnCapnhat.DataPropertyName = $"KY_Q{index}_CAPNHAT";
                columnCapnhat.ColumnIndex = maxRowSS_CK;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index++;
            });  
            var maxRowPhanTram_CK = maxRowsUKQKD+1;
            index = 1;
            
            monthUKQKDOfRanges.ForEach(mth =>
            {
                maxRowPhanTram_CK+=2;
                var columnCapnhat = (XlsxWriterColumn)dataOfMonth.Clone();
                columnCapnhat.ColumnName = $"KY_Q{index}_PHANTRAM";
                columnCapnhat.ColumnCaption = "%";
                columnCapnhat.DataPropertyName = $"KY_Q{index}_PHANTRAM";
                columnCapnhat.ColumnIndex = maxRowPhanTram_CK;
                columnMaps.Add(columnCapnhat);
                
                //Header Quý KHNS
                var mthCell = sheet.Range[beginRow + 1, columnCapnhat.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnCapnhat.ColumnCaption;
                mthCell.ColumnWidth = columnCapnhat.ColumnWidth ?? 12;
                // mthCell.CellStyle.Font.Bold = true;
                mthCell.CellStyle = headerStyle;
                index ++;
            });  

            // So sánh
            maxRowsUKQKD +=2;
            var cellSosanh_CK = sheet.Range[beginRow-1, maxRowsUKQKD, beginRow-1, maxRowsUKQKD + 9];
            cellSosanh_CK.Merge();
            cellSosanh_CK.Text = "So với cùng kỳ năm trước";
            cellSosanh_CK.CellStyle.Font.Bold = true;
            cellSosanh_CK.CreateDefaultStyle();
            cellSosanh_CK.CellStyle.Color = Color.FromArgb(112,173,71);
            cellSosanh_CK.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            cellSosanh_CK.VerticalAlignment =  ExcelVAlign.VAlignCenter;    
             
             // năm
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text = "Tổng cả năm";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q1";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
             sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q2";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q3";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
             maxRowsUKQKD += 2;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Merge();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].Text =  "Q4";
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CreateDefaultStyle();
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].CellStyle = headerStyle;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].VerticalAlignment = ExcelVAlign.VAlignCenter;
            sheet.Range[beginRow, maxRowsUKQKD, beginRow, maxRowsUKQKD + 1].ColumnWidth = 20;
            // ghi chú
            maxRowsUKQKD +=2;
            var columnGC = (XlsxWriterColumn)sumYearColumnKHNS.Clone();
            columnGC.ColumnName = $"GHI_CHU";
            columnGC.ColumnCaption = $"Ghi chú";
            columnGC.DataPropertyName = $"GHI_CHU";
            columnGC.ColumnWidth = 60;
            columnGC.ColumnIndex = maxRowsUKQKD;
            columnMaps.Add(columnGC);
            sheet.Range[beginRow, columnGC.ColumnIndex, beginRow+1, columnGC.ColumnIndex].Merge();
            sheet.Range[beginRow, columnGC.ColumnIndex, beginRow+1, columnGC.ColumnIndex].CreateDefaultStyle();
            sheet.Range[beginRow, columnGC.ColumnIndex, beginRow+1, columnGC.ColumnIndex].Text = columnGC.ColumnCaption;
            sheet.Range[beginRow, columnGC.ColumnIndex, beginRow+1, columnGC.ColumnIndex].ColumnWidth = columnGC.ColumnWidth ?? 20;
            sheet.Range[beginRow, columnGC.ColumnIndex, beginRow+1, columnGC.ColumnIndex].CellStyle = headerStyle;

            var columnCells = columnMaps.ToDictionary(x => x.ColumnName, x => x.ColumnIndex) ;
            var rowIndex =  beginRow+1;
            foreach (DataRow dr in dataTable.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
                var level = Convert.ToInt32(dr["LEVEL"]);
                switch (level)
                {
                    case 0:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Color = Color.FromArgb(255, 242, 204);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Font.Bold = true;
                        // sheet.Range[rowIndex, 4, rowIndex, maxRowsUKQKD].NumberFormat = "0.00%";
                        break;
                    case 1:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Color = Color.FromArgb(142, 169, 219);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Font.Bold = true;
                        break;
                    case 2:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Color = Color.FromArgb(217, 225, 242);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Font.Bold = true;
                        break;
                    case 3:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Color = Color.FromArgb(255, 255, 255);
                        break;
                    case 4:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Color = Color.FromArgb(255, 255, 255);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowsUKQKD].CellStyle.Font.Italic = true;
                        break;
                };
            }
        }
    
        public void BuildSheet_B2_KQKD(IWorkbook workbook, DataTable dataTable, DateTime reportDate)
        {
            var writerConfig = _menoryCacheManager.GetXlsxWriterConfigs()
                                                  .FirstOrDefault(x => x.Type == "B2KQKD_Detail_Template");

            var configColumns = writerConfig.XlsxWriterColumns.ToList();
            var sheet = workbook.Worksheets.Create("B2.KQKD_Detail");
            sheet.EnableSheetCalculations();
            sheet.UsedRangeIncludesFormatting = false;
            sheet.TabColor = ExcelKnownColors.Yellow;
            sheet.IsGridLinesVisible = false;

            sheet.Range["A1:C1"].Merge();
            sheet.Range["A1:C1"].Text = "ƯỚC KẾT QUẢ KINH DOANH " + reportDate.ToString("yyyy");
            sheet.Range["A1:C1"].CellStyle.Font.Size = 11;
            sheet.Range["A1:C1"].CellStyle.Font.Bold = true;

            sheet.Range["A2:B2"].Merge();
            sheet.Range["A2:B2"].Text = "Ngày cập nhật dữ liệu:" ;
            sheet.Range["A2:B2"].CellStyle.Font.Size = 11;

            sheet.Range["C2"].Text =  reportDate.ToString("dd/MM/yyyy");
            sheet.Range["C2"].CellStyle.Font.Size = 11;

            sheet.Range["A3"].Merge();
            sheet.Range["A3"].Text = "Đvt: triệu VNĐ"; 
            sheet.Range["A3"].CellStyle.Font.Size = 11;
            sheet.Range["A3"].CellStyle.Font.Bold = true;
            sheet.Range["A3"].CellStyle.Font.Color = ExcelKnownColors.Red;
            //Create Sheet Header
            // #region Create Sheet Header
            //Defining header style

            IStyle headerStyle = workbook.Styles.Add("B2_HeaderStyle");
            headerStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            headerStyle.Color = Color.FromArgb(142, 169, 219);
            headerStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            headerStyle.VerticalAlignment =  ExcelVAlign.VAlignCenter;
            sheet.Range["A4:A5"].Merge();
            sheet.Range["A4:A5"].Text = "STT";
            sheet.Range["A4:A5"].CellStyle = headerStyle;
            sheet.Range["A4:A5"].ColumnWidth = 10;
            headerStyle.Font.Bold = true;
            sheet.Range["A4:A5"].VerticalAlignment = ExcelVAlign.VAlignCenter;

            sheet.Range["B4:B5"].Merge();
            sheet.Range["B4:B5"].Text = "Code";
            sheet.Range["B4:B5"].CellStyle = headerStyle;
            sheet.Range["B4:B5"].ColumnWidth = 8;
            headerStyle.Font.Bold = true;
            sheet.Range["B4:B5"].VerticalAlignment = ExcelVAlign.VAlignCenter;
            
            sheet.Range["C4:C5"].Merge();
            sheet.Range["C4:C5"].Text = "Nội dung chỉ tiêu";
            sheet.Range["C4:C5"].CellStyle = headerStyle;
            sheet.Range["C4:C5"].ColumnWidth = 34;
            headerStyle.Font.Bold = true;
            sheet.Range["C4:C5"].VerticalAlignment = ExcelVAlign.VAlignCenter;
                        
            var beginRow = 4;
            var isUsingCaption = true;
            var hasComment = false;
            
            var columnMaps = new List<XlsxWriterColumn>();
            columnMaps.AddRange(configColumns.Where(x => x.IsRenderColumn != true));

            //Build số liệu thực tế và kế hoạch
             var columnCells = columnMaps.ToDictionary(x => x.ColumnName, x => x.ColumnIndex);
            var rowIndex = beginRow+1;
            
            var dataOfMonth = configColumns.FirstOrDefault(x => x.ColumnName == "DataOfMonth");
            var currentYear = DateTime.Now.Year;
            var fromPeriodDate = new DateTime(currentYear, 1, 1);
            var toPeriodDate = new DateTime(currentYear, 12, 31);
            var monthOfRanges = DateTimeHelper.MonthOfRanges(fromPeriodDate, toPeriodDate);
            var maxRows = columnMaps.Count();
            var index =0;
            var oldYear = 0;
            monthOfRanges.ForEach(mth =>
            {
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    index++;
                }
                var mthOfYear= new DateTime(mth.Year, mth.Month, 1);
                var columnHeader = (XlsxWriterColumn)dataOfMonth.Clone();

                
                columnHeader.ColumnName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnCaption =  mthOfYear.ToString("MM");
                columnHeader.DataPropertyName = $"N{index}_T{mth.Month}";
                columnHeader.ColumnIndex = ++maxRows;
                
                //Header Tháng dữ liệu
                var mthCell = sheet.Range[beginRow , columnHeader.ColumnIndex];
                mthCell.CreateDefaultStyle();
                mthCell.Text = columnHeader.ColumnCaption;
                mthCell.ColumnWidth = columnHeader.ColumnWidth ?? 12;
                mthCell.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                //Header Thực tế/Kế Hoạch
                var cell = sheet.Range[beginRow + 1, columnHeader.ColumnIndex];
                
                if (mthOfYear.Month < reportDate.Month)
                    cell.Value = "Thực tế";
                    
                else
                    cell.Value = "Kế hoạch";
                cell.CreateDefaultStyle();
                cell.ColumnWidth = columnHeader.ColumnWidth??11;
                cell.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                columnMaps.Add(columnHeader);
                int startRow = 3; // Dòng bắt đầu tính tổng
                int endRow = rowIndex;
                int totalColumns = columnHeader.ColumnIndex; // Số lượng cột cần tính tổng (D -> F hoặc nhiều hơn)

                // Gán công thức cho dòng 3
                for (int colIndex = 4; colIndex <= totalColumns; colIndex++) // Ví dụ: Bắt đầu từ cột 4 (D)
                {
                    // Thiết lập công thức tổng cho từng cột tại dòng 3
                    var formulaCell = sheet.Range[beginRow, colIndex];
                    formulaCell.Formula = $"SUM({(startRow, colIndex)}:{(endRow, colIndex)})";
                    formulaCell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignRight; // Canh phải cho ô
                    formulaCell.CellStyle.Font.Bold = true; // In đậm cho ô tổng
                }
            });
            columnMaps = columnMaps.OrderBy(x => x.ColumnIndex).ToList();
            var sumYearColumn = configColumns.FirstOrDefault(x => x.ColumnName == "SumOfYear");
            var yearOfRanges = DateTimeHelper.YearOfRanges(fromPeriodDate,toPeriodDate);
            index = 1;
            yearOfRanges.ForEach (year => {
                var columnTong = (XlsxWriterColumn)sumYearColumn.Clone();
                columnTong.ColumnName = $"TONG_N{index}";
                columnTong.ColumnCaption = $"TỔNG";
                columnTong.DataPropertyName =$"TONG_N{index}";
                columnTong.ColumnIndex = ++maxRows;
                columnMaps.Add(columnTong);
                index++;
                //header
                var cellTong = sheet.Range[beginRow, columnTong.ColumnIndex,beginRow+ 1,columnTong.ColumnIndex];
                cellTong.Merge();
                cellTong.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                cellTong.Text = columnTong.ColumnCaption;
                cellTong.ColumnWidth = columnTong.ColumnWidth ??11;
                cellTong.CreateDefaultStyle();
            });
            index =0;
            oldYear = 0;
            var maxRowNS =  maxRows ++;
            monthOfRanges.ForEach(mth =>
            {
                if (oldYear != mth.Year)
                {
                    oldYear = mth.Year;
                    index++;
                }
                var mthOfYear= new DateTime(mth.Year, mth.Month, 1);
                var columnHeader = (XlsxWriterColumn)dataOfMonth.Clone();

                
                columnHeader.ColumnName = $"NS{index}_T{mth.Month}";
                columnHeader.ColumnCaption =  mthOfYear.ToString("MM");
                columnHeader.DataPropertyName = $"NS{index}_T{mth.Month}";
                columnHeader.ColumnIndex = maxRowNS++;
                
                //Header Tháng ngân sách dữ liệu
                var mthCellNS = sheet.Range[beginRow , columnHeader.ColumnIndex];
                mthCellNS.CreateDefaultStyle();
                mthCellNS.Text = columnHeader.ColumnCaption;
                mthCellNS.ColumnWidth = columnHeader.ColumnWidth ?? 12;
                mthCellNS.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                //Header ngân sách
                var cellNS = sheet.Range[beginRow + 1, columnHeader.ColumnIndex+1];
                
                cellNS.CreateDefaultStyle();
                cellNS.ColumnWidth = columnHeader.ColumnWidth??11;
                cellNS.Text = "Ngân sách";
                cellNS.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                columnMaps.Add(columnHeader);
            });
            columnMaps = columnMaps.OrderBy(x => x.ColumnIndex).ToList();
            index = 1;
            yearOfRanges.ForEach (year => {
                var columnTongNS = (XlsxWriterColumn)sumYearColumn.Clone();
                columnTongNS.ColumnName = $"TONG_NS{index}";
                columnTongNS.ColumnCaption = $"TỔNG";
                columnTongNS.DataPropertyName =$"TONG_NS{index}";
                columnTongNS.ColumnIndex = ++maxRowNS;
                columnMaps.Add(columnTongNS);
                index++;
                //header ngân sách tổng
                var cellTongNS = sheet.Range[beginRow, columnTongNS.ColumnIndex,beginRow+ 1,columnTongNS.ColumnIndex];
                cellTongNS.Merge();
                cellTongNS.CellStyle = headerStyle;
                headerStyle.Font.Bold = true;
                cellTongNS.Text = columnTongNS.ColumnCaption;
                cellTongNS.ColumnWidth = columnTongNS.ColumnWidth ??11;
                cellTongNS.CreateDefaultStyle();
            });
            columnMaps = columnMaps.OrderBy(x => x.ColumnIndex).ToList();



            // #endregion Create Sheet Header
           
            sheet.CreateHeaderRow(columnMaps, beginRow, out columnCells, isUsingCaption, hasComment, headerStyle);


            // #endregion Create Sheet Header
           

            foreach (DataRow dr in dataTable.Rows)
            {
                sheet.CreateDataRow(dr, columnCells, columnMaps, beginRow, ref rowIndex);
                var level = Convert.ToInt32(dr["LEVEL"]);
                switch (level)
                {
                    case 0:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Color = Color.FromArgb(255, 242, 204);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Font.Bold = true;
                        break;
                    case 1:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Color = Color.FromArgb(142, 169, 219);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Font.Bold = true;
                        break;
                    case 2:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Color = Color.FromArgb(217, 225, 242);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Font.Bold = true;
                        break;
                    case 3:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Color = Color.FromArgb(255, 255, 255);
                        break;
                    case 4:
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Color = Color.FromArgb(255, 255, 255);
                        sheet.Range[rowIndex, 1, rowIndex, maxRowNS].CellStyle.Font.Italic = true;
                        break;
                };
                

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

        public async Task<IPagedResult<EstimateExportHistoryDto>> FilterAsync(PagingDto pagingDto, EstimateExportHistoryFilterDto filterDto)
        {
           var query = _historyRepository.Query();
            if (!filterDto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterDto.SearchKey, x => x.Name);
            if (!filterDto.Status.IsNullOrWhiteSpace())
                query = query.Where(x => x.Status == filterDto.Status);
            else
                query = query.Where(x => x.Status != EstimateExportStatus.Canceled.ToString());
            if (filterDto.ReportDate.HasValue)
                query = query.Where(x => x.ReportDate.Year == filterDto.ReportDate);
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
            var result = new PagedResult<EstimateExportHistoryDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<EstimateExportHistoryDto[]>(items),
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

            if (template.Status != EstimateExportStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = EstimateExportStatus.Expired.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _historyRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;
            string notifyMsg = $"File Ước KQKD phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã từ chối. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportEstimate),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportEstimate)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportEstimate,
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
                "[dbo].[usp_Estimate_UpdateStatus]",
                queryKeyParams,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> ApproveAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ConfirmAsync");
            var template = await _historyRepository.Query(x => x.Id == dto.Id).FirstOrDefaultAsync();
            if (template == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            if (template.Status != EstimateExportStatus.Confirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _historyRepository.Query(x => x.ReportDate == template.ReportDate
                                                && x.Status == EstimateExportStatus.InEffect.ToString())
                                        .ExecuteUpdate(p => p.SetProperty(x => x.Status, x => EstimateExportStatus.Expired.ToString())
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    template.Status = EstimateExportStatus.InEffect.ToString();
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
            string notifyMsg = $"File Ước KQKD phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã phê duyệt. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportEstimate),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportEstimate)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportEstimate,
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

            if (template.Status != EstimateExportStatus.AwaitConfirmed.ToString())
                throw new BusinessException("Invalid status", AppErrorCode.INVALID_STATUS);

            template.Status = EstimateExportStatus.Canceled.ToString();
            template.ConfirmedAt = DateTime.UtcNow;
            template.ConfirmedBy = _currentSession.UserId;
            await _historyRepository.UpdateAsync(template);
            var isSuccess = await _coreUnitOfWork.CompleteAsync() > 0;
            string notifyMsg = $"File Ước KQKD phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã hủy bỏ. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportEstimate),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportEstimate)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportEstimate,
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

            if (template.Status != EstimateExportStatus.AwaitConfirmed.ToString())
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

                    template.Status = EstimateExportStatus.Confirmed.ToString();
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
            string notifyMsg = $"File Ước KQKD phiên bản {TemplateUploadParamName.Version} kỳ báo cáo {TemplateUploadParamName.PeriodName} ngày {TemplateUploadParamName.Date} đã xác nhận. Bấm vào để xem chi tiết.";
            BackgroundJob.Enqueue(() => _notificationService.PushTemplateNotificationAsync(new NotificationCreateDto()
            {
                CreatedBy = template.CreatedBy,
                ModuleName = string.Format(FeatureName.ReportEstimate),
                Message = notifyMsg.Replace(TemplateUploadParamName.Version, template.Version)
                                   .Replace(TemplateUploadParamName.PeriodName, template.ReportDate.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.Date, template.CreatedAt.ToString("dd/MM/yyyy"))
                                   .Replace(TemplateUploadParamName.ModuleName, _menoryCacheManager.GetFeatureDescription(FeatureName.ReportEstimate)),
                RefId = template.Id.ToString(),
                RefType = FeatureName.ReportEstimate,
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
