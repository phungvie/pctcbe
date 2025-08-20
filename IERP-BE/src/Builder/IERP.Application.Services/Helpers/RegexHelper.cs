using System.Text.RegularExpressions;
using IERP.Common.Extensions;

namespace IERP.Services.Helpers
{
    public static class RegexHelper
    {
        public static bool IsMatchPattern(string strValue, string pattern)
        {
            if (strValue.IsNullOrWhiteSpace())
                return true;

            Regex validateNumberRegex = new Regex(pattern);
            if (!validateNumberRegex.IsMatch(strValue))
                return false;

            return true;
        }
    }
}
