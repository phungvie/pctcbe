namespace IERP.Common.Extensions
{
    public static class ObjectExtensions
    {
        public static T As<T>(this object obj)
            where T : class
        {
            return (T)obj;
        }

        public static void SetProperties(this object obj, Dictionary<string, object> dicPropertiesToUpdate = null)
        {
            var typeOfEntity = obj.GetType();
            foreach (KeyValuePair<string, object> entry in dicPropertiesToUpdate)
            {
                typeOfEntity.GetProperty(entry.Key)?.SetValue(obj, entry.Value);
            }
        }
    }
}
