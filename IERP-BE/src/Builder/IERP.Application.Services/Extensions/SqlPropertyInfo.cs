using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace IERP.Application.Services.Extensions
{
    public class SqlPropertyInfo
    {
        public SqlPropertyInfo(PropertyInfo propertyInfo)
        {
            PropertyInfo = propertyInfo;
            var columnAttr = PropertyInfo.GetCustomAttribute<ColumnAttribute>();
            if (!string.IsNullOrEmpty(columnAttr?.Name))
                SqlColumnName = ColumnAttrName = columnAttr.Name;
            else
                SqlColumnName = PropertyInfo.Name;

            IsPrimaryKey = PropertyInfo.GetCustomAttribute<KeyAttribute>() != null;
            IsNotMapped = PropertyInfo.GetCustomAttribute<NotMappedAttribute>() != null;
            IsNullable = propertyInfo.PropertyType.IsGenericType && propertyInfo.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        public PropertyInfo PropertyInfo { get; }

        public bool IsPrimaryKey { get; set; }

        public bool IsNotMapped { get; set; }

        public string ColumnAttrName { get; set; }

        public string SqlColumnName { get; set; }

        public bool IsNullable { get; set; }

        public virtual string PropertyName => PropertyInfo.Name;
    }
}
