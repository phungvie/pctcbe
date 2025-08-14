using AutoMapper;
using Common.Extensions;
using Dapper;
using Humanizer;
//using DocumentFormat.OpenXml.Bibliography;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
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
using IERP.Common.Models.Common;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Services.Helpers;
using IERP.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.Implementation;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace IERP.Application.Services.Implementations
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private readonly IMenoryCacheManager _menoryCacheManager;

        private readonly IApiSession _currentSession;

        private IRepository<Company> _companiesRepository => _coreUnitOfWork.GetRepository<Company>();

        private IRepository<XlsxReaderConfig> _xlsxReaderConfigRepository => _coreUnitOfWork.GetRepository<XlsxReaderConfig>();

        private IRepository<XlsxReaderSetProperty> _readerSetPropertyRepository => _coreUnitOfWork.GetRepository<XlsxReaderSetProperty>();

        private IRepository<XlsxWriterConfig> _xlsxWriterConfigRepository => _coreUnitOfWork.GetRepository<XlsxWriterConfig>();

        private IRepository<XlsxWriterSPParam> _xlsxWriterSPParamRepository => _coreUnitOfWork.GetRepository<XlsxWriterSPParam>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        private IRepository<Department> _departmentsRepository => _coreUnitOfWork.GetRepository<Department>();

        public CompanyService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IMapper mapper,
            IApiSession currentSession,
            IMenoryCacheManager menoryCacheManager,
            ILogger<QuestionService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentSession;
            _mapper = mapper;
            _logger = logger;
            _menoryCacheManager = menoryCacheManager;
        }

        public async Task<IPagedResult<CompanyDto>> FilterAsync(PagingDto pagingDto, CompanyFilterDto filterdto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _companiesRepository.Query();
            if (!filterdto.SearchKey.IsNullOrWhiteSpace())
                query = query.SearchByFields(filterdto.SearchKey, o => o.No, o => o.Name);

            var total = await query.CountAsync();
            var companies = await query.OrderBy(x => x.No)
                                       .PageBy(pagingDto.PageNumber * pagingDto.PageSize, pagingDto.PageSize)
                                       .ToArrayAsync();

            var result = new PagedResult<CompanyDto>
            {
                PageIndex = pagingDto.PageNumber,
                PageSize = pagingDto.PageSize,
                TotalCount = total,
                Items = _mapper.Map<CompanyDto[]>(companies),
                TotalPages = (int)Math.Ceiling(total / (double)pagingDto.PageSize)
            };
            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<CompanyDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var company = await _companiesRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (company == null)
            {
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);
            }
            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<CompanyDto>(company);
        }

        public async Task<bool> UpdateAsync(CompanyUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var company = await _companiesRepository.FindByIdAsync(dto.Id);
            if (company == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var existingCompany = await _companiesRepository.Query(o => o.No == dto.No.Trim() && o.Id != company.Id).FirstOrDefaultAsync();
            if (existingCompany != null)
                throw new BusinessException($"Company with Code = {dto.No} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

            company = _mapper.Map(dto, company);
            await _companiesRepository.UpdateAsync(company);
            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> CreateAsync(CompanyCreateDto dto)
        {
            _logger.LogInformation("Begin: CreateAsync");
            var company = _mapper.Map<Company>(dto);
            company.Id = Guid.NewGuid();
            var existingCompany = await _companiesRepository.Query(o => o.No == company.No).FirstOrDefaultAsync();
            if (existingCompany != null)
                throw new BusinessException($"Company with Code = {dto.No} already exists", AppErrorCode.COMPANY_ALREADY_EXISTS);

            int count = await _companiesRepository.CountAsync();
            company.SortOrder = count + 1;
            await _companiesRepository.InsertAsync(company);
            _logger.LogInformation("End: CreateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ImportAsync(UploadFileDto uploadFileDto)
        {
            ExcelHelper.ValidateXlsxFile(uploadFileDto.File);
            var readerConfig = _menoryCacheManager.GetXlsxReaderConfigs().FirstOrDefault(x => x.SheetType == TemplateUploadType.Company.ToString());
            var companies = new List<Company>();
            Dictionary<string, string> dicPropertiesMaps = readerConfig.XlsxReaderColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            var configColumnConter = dicPropertiesMaps.Count();
            var stream = uploadFileDto.File.OpenReadStream();
            var filePath = Path.Combine($"{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);
            var replateColumnConter = 0;
            var dataTable = new DataTable();
            try
            {
                using (var fileStream = new FileStream(uploadFilePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    await uploadFileDto.File.CopyToAsync(fileStream);
                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication application = excelEngine.Excel;
                        fileStream.Position = 0;
                        IWorkbook workbook = application.Workbooks.Open(fileStream, ExcelOpenType.Automatic, ExcelParseOptions.Default);
                        var worksheet = workbook.Worksheets[readerConfig.DataSheetIndex];
                        worksheet.UsedRangeIncludesFormatting = false;
                        worksheet.ExportDataTableEvent += (ExportDataTableEventArgs e) =>
                        {
                            if (e.CellRange.HasDateTime)
                            {
                                e.DataTableValue = e.CellRange.DateTime.ToString("dd/MM/yyyy");
                            }
                        };
                        dataTable = worksheet.ExportDataTable(worksheet.UsedRange, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues | ExcelExportDataTableOptions.ColumnNames);
                        var dtColumns = dataTable.Columns;
                        foreach (DataColumn col in dtColumns)
                        {
                            var strColumnName = col.ColumnName.Trim();
                            if (dicPropertiesMaps.ContainsKey(strColumnName))
                            {
                                col.ColumnName = dicPropertiesMaps.GetValueOrDefault(strColumnName);
                                replateColumnConter++;
                            }
                        }
                        if (replateColumnConter != configColumnConter)
                            throw new BusinessException(string.Format("Không đúng cấu trúc file mẫu {0}.", uploadFileDto.File.FileName), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);

                        fileStream.Dispose();
                        excelEngine.Dispose();
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Error at: {nameof(ImportAsync)}, Detail: {e}");
                throw new BusinessException(e.Message.ReplaceErrorMessage(dicPropertiesMaps), AppErrorCode.INVALID_DATA_FILE);
            }
            var validateData = new DataSet();
            if (readerConfig.HasCheckDataIsValid || readerConfig.HasSetPropertyValue)
            {
                validateData = InitDataOfSheet(readerConfig.Id, XlsxConfigType.Reader, readerConfig.StoredProcedureName);
            }
            var errors = ValidationDataHelper.ValidationData(dataTable, validateData, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                throw new BusinessException(string.Join(Environment.NewLine, errors), AppErrorCode.INVALID_DATA_FILE);
            }
            var jsonData = dataTable.ToJsonString(isIgnoreNull: false);
            companies = jsonData.DeserializeObject<List<Company>>();
            companies = companies.DistinctBy(c => c.No).ToList();
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = await _readerSetPropertyRepository.Query(x => x.XlsxReaderConfigId == readerConfig.Id).ToListAsync();
                ValidationDataHelper.SetPropertyData(companies, validateData, setDataColumns);
            }
            if (!companies.Any())
            {
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            }
            var existingCompanyCode = await _companiesRepository.Query().Select(x => x.No).ToListAsync();
            companies = companies.Where(c => !existingCompanyCode.Contains(c.No)).ToList();
            var insertCount = companies.Count();
            var currentCompaniesCount = await _companiesRepository.Query().Select(x => x.SortOrder).DefaultIfEmpty().MaxAsync();
            companies.ForEach(x =>
            {
                currentCompaniesCount++;
                x.SortOrder = currentCompaniesCount;
            });
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _companiesRepository.BulkInsertAsync(companies);
                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                    isSuccess = true;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: ImportAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }

        private DataSet InitDataOfSheet(Guid configId, string configType, string storedProcedureName)
        {
            if (storedProcedureName.IsNullOrWhiteSpace())
                return new DataSet();

            var configParams = _menoryCacheManager.GetParamsConfig(configId);
            var dymcParams = new DynamicParameters();
            configParams.ForEach(c =>
            {
                string strParamValue = c.ParamValue;
                switch (c.DataType)
                {
                    case "String":
                        dymcParams.Add(c.ParamName, strParamValue, DbType.String);
                        break;
                    case "Boolean":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : bool.Parse(strParamValue), DbType.Boolean);
                        break;
                    case "Interger":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : int.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Double":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : double.Parse(strParamValue), DbType.Int32);
                        break;
                    case "Guid":
                        dymcParams.Add(c.ParamName, strParamValue == null ? null : Guid.Parse(strParamValue), DbType.Guid);
                        break;
                    case "DateTime":
                        Regex validateDateRegex = new Regex(RegexConstants.IntegerNumber);
                        if (strParamValue == null)
                            dymcParams.Add(c.ParamName, null, DbType.DateTime2);
                        else if (validateDateRegex.IsMatch(strParamValue))
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : long.Parse(strParamValue).FromUnixTimeStamp(), DbType.DateTime2);
                        else
                            dymcParams.Add(c.ParamName, strParamValue == null ? null : DateTime.ParseExact(strParamValue, CommonConstants.DefaultDateTimeFormat, CultureInfo.CurrentCulture), DbType.DateTime2);
                        break;
                }
            });
            var ds = new DataSet();
            var results = _coreUnitOfWork.Connection.ExecuteReader(storedProcedureName, dymcParams, commandTimeout: 60, commandType: CommandType.StoredProcedure);
            int readIndex = 0;
            do
            {
                DataTable dt = new DataTable();
                dt.TableName = string.Format("Table{0}", readIndex == 0 ? "" : readIndex.ToString());
                dt.Load(results);
                ds.Tables.Add(dt);
                readIndex++;
            } while (!results.IsClosed);
            return ds;
        }

        public async Task<FileDescription> DownloadTemplateAsync()
        {
            _logger.LogInformation("Begin: DownloadTemplateAsync");
            var sheetConfigs = await _xlsxWriterConfigRepository.Query(x => x.Type == TemplateUploadType.Company.ToString())
                                                                .Include(x => x.XlsxWriterColumns)
                                                                .OrderBy(x => x.SheetIndex)
                                                                .ToListAsync();

            string fileName = sheetConfigs.Where(x => !x.FileName.IsNullOrWhiteSpace()).Select(x => x.FileName).FirstOrDefault();
            if (fileName.IsNullOrWhiteSpace())
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);

            MemoryStream ms = new MemoryStream();
            using (ExcelEngine excelEngine = new ExcelEngine())
            {
                IApplication application = excelEngine.Excel;
                application.DefaultVersion = ExcelVersion.Xlsx;
                IWorkbook workbook = application.Workbooks.Create(0);
                workbook.StandardFont = "Arial";
                workbook.StandardFontSize = 9;
                sheetConfigs.ForEach(cfg =>
                {
                    DataSet dataSet = new DataSet();
                    if (cfg.HasDataInitialization)
                        dataSet = InitDataOfSheet(cfg.Id, XlsxConfigType.Writer, cfg.StoredProcedureName);
                    else
                    {
                        var dt = DataTableHelper.FakeDataOfSheet(cfg.XlsxWriterColumns);
                        dataSet.Tables.Add(dt);
                    }
                    workbook.CreateSheet(cfg.SheetName, dataSet.Tables[0], cfg.XlsxWriterColumns, out string logDataRange, cfg.HasUseColumnCaption, cfg.HasUseComment);
                });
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
            _logger.LogInformation("End: DownloadTemplateAsync");
            return fileResult;
        }

        public async Task<bool> DeleteAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: DeleteAsync");
            var company = await _companiesRepository.FindByIdAsync(dto.Id);
            if (company == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            // Kiem tra co ban ghi department nao thuoc company dang hoat dong khong
            var checkDepartment = await _departmentsRepository.Query().AnyAsync(d => d.CompanyId == company.Id && !d.IsDeleted);
            if (checkDepartment)
                throw new BusinessException($"At least 1 record department is active", AppErrorCode.ONE_RECORE_IS_ACTIVE);

            await _companiesRepository.DeleteAsync(company);

            _logger.LogInformation("End: DeleteAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> DeleteAllAsync()
        {
            _logger.LogInformation("Begin: DeleteAllAsync");
            var isSuccess = false;
            var dateNow = DateTime.UtcNow;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    _companiesRepository.Query()
                                        .ExecuteUpdate(p => p.SetProperty(x => x.IsDeleted, x => true)
                                                            .SetProperty(x => x.ModifiedBy, x => _currentSession.UserId)
                                                            .SetProperty(x => x.ModifiedAt, x => dateNow));

                    isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    _logger.LogError($"Rollback: DeleteAllAsync Error occurred: {e.Message}");
                    isSuccess = false;
                }
            }
            return isSuccess;
        }
    }
}
