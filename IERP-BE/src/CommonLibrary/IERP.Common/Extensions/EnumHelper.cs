using System.ComponentModel;

namespace IERP.Common.Extensions
{
    public class EnumHelper
    {
        public static T? GetValueFromDescription<T>(string description) where T : struct
        {
            var type = typeof(T);
            if (!type.IsEnum) return default(T);
            foreach (var field in type.GetFields())
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                        return (T)field.GetValue(null);
                }
                else
                {
                    if (field.Name == description)
                        return (T)field.GetValue(null);
                }
            }
            return null;
        }
    }
}
