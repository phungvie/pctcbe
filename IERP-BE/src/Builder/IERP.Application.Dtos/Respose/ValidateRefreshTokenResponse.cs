namespace IERP.Application.Dtos.Respose
{
    public class ValidateRefreshTokenResponse : BaseResponse
    {
        public Guid UserId { get; set; }

        public string? TokenInstanceId { get; set; }
    }
}
