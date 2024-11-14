using System.Text.Json.Serialization;

namespace IERP.Application.Dtos.Respose
{
    public class BaseResponse
    {
        [JsonIgnore()]
        public bool IsSuccess { get; set; } = true;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Error Error { get; set; }

        public BaseResponse()
        {
        }

        public BaseResponse(bool isSuccess)
        {
            this.IsSuccess = isSuccess;
        }

        public BaseResponse(string errorMessage, bool success = false)
        {
            this.Error = new Error(errorMessage);
            IsSuccess = success;
        }

        public BaseResponse(Error error, bool success = false)
        {
            this.Error = error;
            IsSuccess = success;
        }
    }
}
