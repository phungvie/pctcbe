using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace IERP.Common.Extensions
{
    public static class TypeExtensions
    {
        private static string DefaultSchema = "dbo";

        public static Func<PropertyInfo, bool> GetPrimitivePropertiesPredicate()
        {
            return p => p.CanWrite && (p.PropertyType.IsValueType || p.GetCustomAttributes<ColumnAttribute>().Any() || p.PropertyType == typeof(string) || p.PropertyType == typeof(byte[]));
        }
    }
}
