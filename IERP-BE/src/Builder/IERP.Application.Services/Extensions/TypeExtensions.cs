using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using IERP.Common.Extensions;
using IERP.Common.Libraries.MemoryCache;

namespace IERP.Application.Services.Extensions
{
    public static class TypeExtensions
    {
        private static string DefaultSchema = "dbo";

        public static string GetTableName(this Type entityType)
        {
            return MemoryCaching.Instance.AddOrGetExisting(entityType.FullName, () =>
            {
                TableAttribute attr = entityType.GetCustomAttributes(false).OfType<TableAttribute>().FirstOrDefault();
                return string.Format("{0}.{1}", attr?.Schema ?? DefaultSchema, attr?.Name ?? nameof(Type));
            });
        }

        public static IEnumerable<string> GetSelectProps(this Type entityType)
        {
            var keyCache = string.Format($"Cache_SELECTPROPS_{entityType.FullName}");
            var hierarchies = MemoryCaching.Instance.AddOrGetExisting(keyCache, () =>
            {
                var tableName = GetTableName(entityType);
                var sbColumns = new List<string>();
                var sqlProps = GetSqlProperties(entityType).Where(x => !x.IsNotMapped).ToList();
                sqlProps.ForEach(sqlProp =>
                {
                    if (sqlProp.ColumnAttrName.IsNullOrWhiteSpace())
                        sbColumns.Add(sqlProp.PropertyName);
                    else
                        sbColumns.Add($"{sqlProp.SqlColumnName} AS {sqlProp.PropertyName}");
                });
                return sbColumns;
            });
            return hierarchies;
        }

        public static IEnumerable<SqlPropertyInfo> GetSqlProperties(Type entityType)
        {
            var keyCache = string.Format($"Cache_TypeProps_{entityType.FullName}");
            var props = MemoryCaching.Instance.AddOrGetExisting(keyCache, () =>
            {
                var sqlProps = entityType.GetProperties().Where(p => p.GetCustomAttribute<NotMappedAttribute>() == null);
                return sqlProps.Where(ExpressionHelper.GetPrimitivePropertiesPredicate()).Select(o => new SqlPropertyInfo(o));
            });
            return props;
        }
    }
}
