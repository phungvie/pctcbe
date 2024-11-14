using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace IERP.Application.Services.Extensions
{
    internal static class ExpressionHelper
    {
        public static Func<PropertyInfo, bool> GetPrimitivePropertiesPredicate()
        {
            return p => p.CanWrite && (p.PropertyType.IsValueType || p.GetCustomAttributes<ColumnAttribute>().Any() || p.PropertyType == typeof(string) || p.PropertyType == typeof(byte[]));
        }
    }
}
