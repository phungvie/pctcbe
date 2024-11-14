using System.Globalization;
using System.Text.RegularExpressions;
using IERP.Common.Exceptions;

namespace IERP.Common.Extensions
{
    public static class StringExtensions
    {
        private const string LOWER_CASE = "abcdefghijklmnopqursuvwxyz";

        private const string UPPER_CAES = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string NUMBERS = "123456789";

        private static string[] VietNamChar = {
            "aAeEoOuUiIdDyY",
            "áàạảãâấầậẩẫăắằặẳẵ",
            "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
            "éèẹẻẽêếềệểễ",
            "ÉÈẸẺẼÊẾỀỆỂỄ",
            "óòọỏõôốồộổỗơớờợởỡ",
            "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
            "úùụủũưứừựửữ",
            "ÚÙỤỦŨƯỨỪỰỬỮ",
            "íìịỉĩ",
            "ÍÌỊỈĨ",
            "đ",
            "Đ",
            "ýỳỵỷỹ",
            "ÝỲỴỶỸ"
        };

        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }

        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        public static int ParseInt(this string value)
        {
            int result;
            if (!string.IsNullOrWhiteSpace(value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            throw new InvalidArgumentException();
        }

        public static string EnsureStartsWith(this string str, string c)
        {
            return EnsureStartsWith(str, c, StringComparison.Ordinal);
        }

        public static string EnsureStartsWith(this string str, string c, StringComparison comparisonType)
        {
            if (str == null)
            {
                throw new ArgumentNullException(nameof(str));
            }

            if (str.StartsWith(c.ToString(), comparisonType))
            {
                return str;
            }

            return c + str;
        }

        public static string ConvertSearchKey(string searchKey)
        {
            return searchKey == null || searchKey.Length == 0 ? null : "%" + searchKey + "%";
        }

        public static string SafeToString(this object value)
        {
            return value == null ? string.Empty : value.ToString();
        }

        /// <summary>
        /// Gets a substring of a string from end of the string.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="str"/> is null</exception>
        /// <exception cref="ArgumentException">Thrown if <paramref name="len"/> is bigger that string's length</exception>
        public static string Right(this string str, int len)
        {
            if (str == null)
            {
                throw new ArgumentNullException("str");
            }

            if (str.Length < len)
            {
                throw new ArgumentException("len argument can not be bigger than given string's length!");
            }

            return str.Substring(str.Length - len, len);
        }

        public static string ConvertStringIsNull(string searchKey)
        {
            return searchKey == null || searchKey.Length == 0 ? null : searchKey;
        }

        public static string Base64Encode(this string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(this string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static IEnumerable<(string, string)> GetSubsInDelimiters(this string str, string prefixDelimiter = "{{", string suffixDelimiter = "}}")
        {
            string regex = $"\\{prefixDelimiter}(.*?)\\{suffixDelimiter}";
            Regex p = new Regex(regex);
            Match m = p.Match(str);
            var outPutString = new List<(string, string)>();
            while (m.Success)
            {
                outPutString.Add((m.Value, m.Groups[1].Value));
                m = m.NextMatch();
            }
            return outPutString;
        }

        public static string ToCamelCase(this string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));

            return string.Join(".", name.Split('.').Select(n => char.ToLower(n[0], CultureInfo.InvariantCulture) + n.Substring(1)));
        }

        public static string RandomString(int length = 10, bool useLowercase = true, bool useUppercase = true, bool useNumbers = true)
        {
            char[] _password = new char[length];
            string charSet = ""; // Initialise to blank
            System.Random _random = new Random();
            int counter;
            // Build up the character set to choose from
            if (useLowercase) charSet += LOWER_CASE;
            if (useUppercase) charSet += UPPER_CAES;
            if (useNumbers) charSet += NUMBERS;
            for (counter = 0; counter < length; counter++)
            {
                _password[counter] = charSet[_random.Next(charSet.Length - 1)];
            }
            return String.Join(null, _password);
        }
    }
}
