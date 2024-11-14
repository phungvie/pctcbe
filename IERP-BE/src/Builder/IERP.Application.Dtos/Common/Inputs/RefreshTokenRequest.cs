using System.ComponentModel.DataAnnotations;

namespace IERP.Application.Dtos.Common.Inputs
{
    public class RefreshTokenRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string RefreshToken { get; set; }
    }
}
