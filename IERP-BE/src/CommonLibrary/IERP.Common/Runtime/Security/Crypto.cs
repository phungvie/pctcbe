using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using IERP.Common.Dependency;

namespace IERP.Common.Runtime.Security
{
    public static class Crypto
    {
        private const string LOWER_CASE = "abcdefghijklmnopqursuvwxyz";

        private const string UPPER_CAES = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string NUMBERS = "123456789";

        public const int HASH_SIZE = 64; // size 

        public const int ITERATIONS = 1000; // number of pbkdf2 iterations

        private static readonly AppSettings _appSettings = SingletonDependency<IOptions<AppSettings>>.Instance.Value;

        public static string GetConnectionString(string connectionString)
        {
            return GetConnectionStringFromConfig(connectionString);
        }

        private static string GetConnectionStringFromConfig(string connectionString)
        {
            if (!_appSettings.IsEncrypted)
                return connectionString;

            SqlConnectionStringBuilder connBuilder = new SqlConnectionStringBuilder(connectionString);
            connBuilder.UserID = Crypto.Decrypt(connBuilder.UserID, _appSettings.KeyCode);
            connBuilder.Password = Crypto.Decrypt(connBuilder.Password, _appSettings.KeyCode);
            return connectionString;
        }

        public static string Decrypt(string toDecrypt, string keyCode)
        {
            bool useHashing = true;
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(toDecrypt);

            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(keyCode));
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(keyCode);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        public static byte[] GetSecureSalt(int count = 32)
        {
            return RandomNumberGenerator.GetBytes(count);
        }

        public static string EncryptPassword(string strPassword, byte[] salt)
        {
            byte[] hashedBytes = KeyDerivation.Pbkdf2(
                strPassword,
                salt,
                KeyDerivationPrf.HMACSHA512,
                ITERATIONS,
                HASH_SIZE);
            return Convert.ToBase64String(hashedBytes);
        }

        public static string GeneratePassword(bool useLowercase = true, bool useUppercase = true, bool useNumbers = true, int passwordSize = 10)
        {
            char[] _password = new char[passwordSize];
            string charSet = ""; // Initialise to blank
            System.Random _random = new Random();
            int counter;
            // Build up the character set to choose from
            if (useLowercase) charSet += LOWER_CASE;
            if (useUppercase) charSet += UPPER_CAES;
            if (useNumbers) charSet += NUMBERS;
            for (counter = 0; counter < passwordSize; counter++)
            {
                _password[counter] = charSet[_random.Next(charSet.Length - 1)];
            }
            return String.Join(null, _password);
        }
    }
}
