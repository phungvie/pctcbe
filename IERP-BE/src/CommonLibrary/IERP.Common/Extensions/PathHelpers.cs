using System.Reflection;

namespace IERP.Common.Extensions
{
    public static class PathHelpers
    {
        public static string GetApplicationRoot() => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    }
}
