using System.Text.Json.Serialization;
using IERP.Common.Enums;

namespace IERP.Application.Dtos.Respose
{
    public class Error
    {
        public Error()
        {
        }

        public Error(string message)
        {
            this.ErrorMessage = message;
        }

        public Error(string message, AppErrorCode errorCode)
        {
            this.ErrorCode = (int)errorCode;
            this.ShortDescription = errorCode.ToString();
            this.ErrorMessage = message;
        }

        public Error(string message, AppErrorCode errorCode, object errorData)
        {
            this.ErrorCode = (int)errorCode;
            this.ShortDescription = errorCode.ToString();
            this.ErrorMessage = message;
            this.ErrorData = errorData;
        }

        public int ErrorCode { get; set; } = (int)AppErrorCode.SUCCESS;

        public string ShortDescription { get; set; } = AppErrorCode.SUCCESS.ToString();

        public string ErrorMessage { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object ErrorData { get; set; }
    }
}
