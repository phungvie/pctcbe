using AutoMapper;
using Common.Extensions;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Syncfusion.XlsIO;
using Syncfusion.XlsIO.Implementation;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using IERP.Application.Dtos.Account.Inputs;
using IERP.Application.Dtos.Common;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Application.Dtos.Shared;
using IERP.Application.Dtos.Shared.Inputs;
using IERP.Application.Interfaces;
using IERP.Common.Constants;
using IERP.Common.DbContexts.Instances;
using IERP.Common.Dependency;
using IERP.Common.EFCore.UnitOfWork;
using IERP.Common.Enums;
using IERP.Common.Exceptions;
using IERP.Common.Extensions;
using IERP.Common.Runtime;
using IERP.Common.Runtime.Session;
using IERP.Core.Entities.Common;
using IERP.Services.Helpers;

namespace IERP.Services.Implementations
{
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork<CoreDbContext> _coreUnitOfWork;

        private readonly IApiSession _currentSession;

        private readonly ITokenService _tokenService;

        private readonly IMapper _mapper;

        private readonly ILogger<QuestionService> _logger;

        private IRepository<Question> _questionRepository => _coreUnitOfWork.GetRepository<Question>();

        private IRepository<XlsxReaderConfig> _xlsxReaderConfigRepository => _coreUnitOfWork.GetRepository<XlsxReaderConfig>();

        private IRepository<XlsxReaderSetProperty> _readerSetPropertyRepository => _coreUnitOfWork.GetRepository<XlsxReaderSetProperty>();

        private IRepository<XlsxWriterConfig> _xlsxWriterConfigRepository => _coreUnitOfWork.GetRepository<XlsxWriterConfig>();

        private IRepository<XlsxWriterSPParam> _xlsxWriterSPParamRepository => _coreUnitOfWork.GetRepository<XlsxWriterSPParam>();

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public QuestionService(
            IUnitOfWork<CoreDbContext> coreUnitOfWork,
            IApiSession currentUser,
            ITokenService tokenService,
            IMapper mapper,
            ILogger<QuestionService> logger)
        {
            _coreUnitOfWork = coreUnitOfWork;
            _currentSession = currentUser;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IPagedResult<QuestionDto>> FilterAsync(PagingDto paging, QuestionFilterDto filterDto)
        {
            _logger.LogInformation("Begin: FilterAsync");
            var query = _questionRepository.Query(x => filterDto.IsActive == null || x.IsActive == filterDto.IsActive)
                                           .SearchByFields(filterDto.SearchKey, o => o.No, o => o.Heading, o => o.QsGroup, o => o.CustomerGroup)
                                           .OrderBy(o => o.SortOrder);

            var total = await query.CountAsync();
            var questions = await query.PageBy(paging.PageNumber * paging.PageSize, paging.PageSize).ToArrayAsync();
            var result = new PagedResult<QuestionDto>
            {
                PageIndex = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalCount = total,
                Items = _mapper.Map<QuestionDto[]>(questions),
                TotalPages = (int)Math.Ceiling(total / (double)paging.PageSize)
            };

            _logger.LogInformation("End: FilterAsync");
            return result;
        }

        public async Task<QuestionDto> GetAsync(Guid id)
        {
            _logger.LogInformation("Begin: GetAsync");
            var rating = await _questionRepository.Query(o => o.Id == id).FirstOrDefaultAsync();
            if (rating == null)
                throw new BusinessException($"Object with id = {id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            _logger.LogInformation("End: GetAsync");
            return _mapper.Map<QuestionDto>(rating);
        }

        public async Task<bool> UpdateAsync(QuestionUpdateDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var question = await _questionRepository.FindByIdAsync(dto.Id);
            if (question == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            question = _mapper.Map(dto, question);
            await _questionRepository.UpdateAsync(question);

            _logger.LogInformation("End: UpdateAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ChangeActivityAsync(EntityDto dto)
        {
            _logger.LogInformation("Begin: ChangeActivityAsync");
            var main = await _questionRepository.FindByIdAsync(dto.Id);
            if (main == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            main.IsActive = !(main.IsActive ?? false);
            await _questionRepository.UpdateAsync(main);

            _logger.LogInformation("End: ChangeActivityAsync");
            return (await _coreUnitOfWork.CompleteAsync()) > 0;
        }

        public async Task<bool> ImportAsync(UploadFileDto fileDto)
        {
            ExcelHelper.ValidateXlsxFile(fileDto.File);
            var readerConfig = await _xlsxReaderConfigRepository.Query(x => x.SheetType == TemplateUploadType.Question.ToString())
                                                                .Include(x => x.XlsxReaderColumns.OrderBy(c => c.ColumnIndex))
                                                                .FirstOrDefaultAsync();

            var questions = new List<Question>();
            Dictionary<string, string> dicPropertiesMaps = readerConfig.XlsxReaderColumns.ToDictionary(x => x.ColumnName.Trim(), x => x.MapToProperyName.Trim());
            var configColumnConter = dicPropertiesMaps.Count();
            var stream = fileDto.File.OpenReadStream();
            var filePath = Path.Combine($"{Guid.NewGuid()}-{DateTime.Now.ToSecondsTimestamp()}.xlsx");
            var uploadFilePath = Path.Combine(_appSettings.TemplateFolderName, filePath);
            var replateColumnConter = 0;
            try
            {
                using (var fileStream = new FileStream(uploadFilePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    await fileDto.File.CopyToAsync(fileStream);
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
                        var dataTable = worksheet.ExportDataTable(worksheet.UsedRange, ExcelExportDataTableOptions.TrimColumnNames | ExcelExportDataTableOptions.ComputedFormulaValues | ExcelExportDataTableOptions.ColumnNames);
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
                            throw new BusinessException(string.Format("Không đúng cấu trúc file mẫu {0}.", fileDto.File.FileName), AppErrorCode.INVALID_TEMPLATE_FORMAT_FILE);

                        var jsonData = dataTable.ToJsonString(isIgnoreNull: false);
                        questions = jsonData.DeserializeObject<List<Question>>();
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
            var errors = ValidationDataHelper.ValidationData(questions, validateData, _mapper.Map<IEnumerable<ValidationRuleDto>>(readerConfig.XlsxReaderColumns));
            if (errors.Count() > 0)
            {
                throw new BusinessException(string.Join(Environment.NewLine, errors), AppErrorCode.INVALID_DATA_FILE);
            }
            if (readerConfig.HasSetPropertyValue)
            {
                var setDataColumns = await _readerSetPropertyRepository.Query(x => x.XlsxReaderConfigId == readerConfig.Id).ToListAsync();
                ValidationDataHelper.SetPropertyData(questions, validateData, setDataColumns);
            }
            if (!questions.Any())
            {
                throw new BusinessException("File has no data for import", AppErrorCode.FILE_DATE_EMPTY);
            }
            var insertCount = questions.Count();
            var currentQuestionCount = await _questionRepository.Query().Select(x => x.SortOrder).DefaultIfEmpty().MaxAsync();
            if (insertCount + currentQuestionCount > 100)
            {
                throw new BusinessException("The maximum limit of 100 questions has been exceeded", AppErrorCode.MAXIMUM_QUESTIONS_LIMIT);
            }
            questions.ForEach(x =>
            {
                currentQuestionCount++;
                x.SortOrder = currentQuestionCount;
                x.IsActive = true;
                x.Status = QuestionStatus.Completed.ToString();
            });
            bool isSuccess = false;
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                try
                {
                    await _questionRepository.BulkInsertAsync(questions);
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

            var configParams = _xlsxWriterSPParamRepository.Query(c => c.Id == configId)
                                                           .OrderBy(c => c.SortOrder)
                                                           .ToList();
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
            DataSet ds = new DataSet();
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
            var sheetConfigs = await _xlsxWriterConfigRepository.Query(x => x.Type == TemplateUploadType.Question.ToString())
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
                    DataSet dataset = new DataSet();
                    if (cfg.HasDataInitialization)
                        dataset = InitDataOfSheet(cfg.Id, XlsxConfigType.Writer, cfg.StoredProcedureName);
                    else
                    {
                        var dt = DataTableHelper.FakeDataOfSheet(cfg.XlsxWriterColumns);
                        dataset.Tables.Add(dt);
                    }
                    workbook.CreateSheet(cfg.SheetName, dataset.Tables[0], cfg.XlsxWriterColumns, out string logDataRange, cfg.HasUseColumnCaption, cfg.HasUseComment);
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

        public async Task<bool> ChangeSortOrderAsync(QuestionUpdateOrderDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var question = await _questionRepository.FindByIdAsync(dto.Id);
            if (question == null)
                throw new BusinessException($"Object with id = {dto.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            Question refQuestion;
            if (dto.ChangeType == ChangeOrderType.Increase.ToString())
            {
                refQuestion = await _questionRepository.Query(x => x.SortOrder == question.SortOrder + 1).FirstOrDefaultAsync();
                if (refQuestion != null)
                {
                    refQuestion.SortOrder = question.SortOrder;
                    question.SortOrder = question.SortOrder + 1;
                }
            }
            else
            {
                refQuestion = await _questionRepository.Query(x => x.SortOrder == question.SortOrder - 1).FirstOrDefaultAsync();
                if (refQuestion != null)
                {
                    refQuestion.SortOrder = question.SortOrder;
                    question.SortOrder = question.SortOrder - 1;
                }
            }
            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                await _questionRepository.UpdateAsync(question);
                if (refQuestion != null)
                    await _questionRepository.UpdateAsync(refQuestion);

                var isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                transaction.Commit();
                return isSuccess;
            }
        }

        public async Task<bool> SwapOrderAsync(QuestionSwapOrderDto dto)
        {
            _logger.LogInformation("Begin: UpdateAsync");
            var increaseQuestion = await _questionRepository.Query().FirstOrDefaultAsync(x => x.Id == dto.IncreaseId);
            var reduceQuestion = await _questionRepository.Query().FirstOrDefaultAsync(x => x.Id == dto.ReduceId);
            if (increaseQuestion == null || reduceQuestion == null)
                throw new BusinessException($"Object with id = {increaseQuestion.Id} or Id = {reduceQuestion.Id} not found", AppErrorCode.OBJECT_NOT_FOUND);

            var sortOrder = reduceQuestion.SortOrder;
            reduceQuestion.SortOrder = increaseQuestion.SortOrder;
            increaseQuestion.SortOrder = sortOrder;

            using (var transaction = _coreUnitOfWork.Context.Database.BeginTransaction())
            {
                await _questionRepository.UpdateAsync(reduceQuestion);
                await _questionRepository.UpdateAsync(increaseQuestion);
                var isSuccess = await _coreUnitOfWork.CompleteAsync(transaction: transaction) >= 0;
                transaction.Commit();
                return isSuccess;
            }
        }
    }
}
