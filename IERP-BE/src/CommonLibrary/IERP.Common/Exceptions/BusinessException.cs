using IERP.Common.Enums;

namespace IERP.Common.Exceptions
{
    public class BusinessException : Exception
    {
        public AppErrorCode ErrorCode { get; set; }

        public object ErrorData { get; set; }

        public BusinessException() : base("Business exception")
        {

        }

        public BusinessException(string errorMessage) : base(errorMessage)
        {
        }

        public BusinessException(string errorMessage, AppErrorCode errorCode) : base(errorMessage)
        {
            this.ErrorCode = errorCode;
        }

        public BusinessException(string errorMessage, AppErrorCode errorCode, object errorData) : base(errorMessage)
        {
            this.ErrorCode = errorCode;
            this.ErrorData = errorData;
        }
    }
}
