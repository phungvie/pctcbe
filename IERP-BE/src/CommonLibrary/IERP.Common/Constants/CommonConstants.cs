namespace IERP.Common.Constants
{
    public class CommonConstants
    {
        public static readonly string AllowHeaderXRequestWith = "x-request-with";
        public static readonly string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public static readonly string DefaultImageExtension = ".png";
        public static readonly string DefaultImageContentType = "image/png";
        public static readonly string IgnoreWhere = "1 <> 1";
        public static readonly string FutureShiftDaySymbol = "-";

        public static readonly int DefaultLockInMilliseconds = 60 * 1000;
        public static readonly int DefaultTimeout = 60;
        public static readonly int DbBulkUpdateTimeout = 300;
        public static readonly int LimitLoop = 50;
        public static readonly int DefaultRetryDelay = 20;
        public static readonly int DefaultRetryCount = 3;
        public static readonly int DefaultCachingExpiration = 60;

        public const int SqlBulkCopyBatchSize = 2000;
        public const int LimitDataReader = 5000;
        public const int MinimumIdsForCreateTempTable = 300;
        public const string DefaultTimeZoneId = "SE Asia Standard Time";
        public const string DefaultDateTimeFormat = "dd/MM/yyyy HH:mm:ss";
        public const string DateFormat = "dd/MM/yyyy";
        public const string DateTimeISO8601StringFormat = "yyyy-MM-ddTHH:mm:ss";
    }
}
