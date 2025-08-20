using Microsoft.Extensions.Logging;
using SqlKata.Compilers;
using SqlKata.Execution;
using System.Data;
using System.Text.Json;
using IERP.Application.Services.Extensions;

namespace IERP.Application.Services.Helpers
{
    public static class DapperQueryHelper
    {
        static readonly ILoggerFactory loggerFactory = new LoggerFactory();

        static readonly ILogger _logger = loggerFactory.CreateLogger(nameof(DapperQueryHelper));

        public static object? GetTemplateItems(this IDbConnection connection, Type entityType, Guid templateUploadId)
        {
            var tableName = entityType.GetTableName();
            var selectProps = entityType.GetSelectProps();
            var compiler = new SqlServerCompiler();
            var db = new QueryFactory(connection, compiler);
            var query = db.Query(tableName).Select(selectProps).Where("IsDeleted", false).Where("TemplateUploadId", templateUploadId);
#if DEBUG
            var sql = compiler.Compile(query).Sql;
            _logger.LogInformation(sql);
#endif

            var results = compiler.Compile(query).Query.Get();
            Type targetType = typeof(List<>).MakeGenericType(entityType);
            var json = JsonSerializer.Serialize(results);
            return JsonSerializer.Deserialize(json, targetType);
        }
    }
}
