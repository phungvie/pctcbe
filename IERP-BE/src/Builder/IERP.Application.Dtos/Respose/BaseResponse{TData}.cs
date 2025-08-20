namespace IERP.Application.Dtos.Respose
{
    [Serializable]
    public class BaseResponse<TData> : BaseResponse
    {
        public TData Data { get; set; }

        public BaseResponse() { }

        public BaseResponse(bool isSuccess) : base(isSuccess) { }

        public BaseResponse(string message, bool isSuccess = false) : base(message, isSuccess) { }

        public BaseResponse(Error error, bool isSuccess = false) : base(error, isSuccess) { }

        public BaseResponse(TData data, bool status = true)
        {
            this.Data = data;
            this.IsSuccess = status;
        }
    }
}
