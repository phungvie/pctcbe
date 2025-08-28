using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IERP.WebApi.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Áp dụng yêu cầu xác thực cho toàn bộ controller
    public class TestController : BaseApiController
    {
        /// <summary>
        /// Endpoint này công khai, không yêu cầu xác thực.
        /// </summary>
        [HttpGet("public")]
        [AllowAnonymous] // Ghi đè [Authorize] ở trên, cho phép truy cập tự do
        public IActionResult GetPublicData()
        {
            return Ok(new { Message = "Đây là dữ liệu công khai, ai cũng có thể thấy.", Timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Endpoint này yêu cầu người dùng phải đăng nhập (có token hợp lệ).
        /// </summary>
        [HttpGet("authenticated")]
        public IActionResult GetAuthenticatedData()
        {
            // Lấy thông tin người dùng từ token đã được xác thực
            var userName = User.Identity?.Name;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy subject 'sub' từ token

            return Ok(new 
            { 
                Message = $"Xin chào '{userName}'! Dữ liệu này chỉ dành cho người đã xác thực.",
                UserId = userId,
                Timestamp = DateTime.UtcNow 
            });
        }

        /// <summary>
        /// Endpoint này yêu cầu người dùng phải có role 'admin'.
        /// </summary>
        [HttpGet("admin-only")]
        // [Authorize(Roles = "admin")] // Chỉ những ai có role 'admin' mới được truy cập
        public IActionResult GetAdminData()
        {
            var userName = User.Identity?.Name;
            return Ok(new 
            { 
                Message = $"Chào mừng Admin '{userName}'! Đây là khu vực dữ liệu tuyệt mật.",
                Timestamp = DateTime.UtcNow 
            });
        }

        /// <summary>
        /// Endpoint này yêu cầu người dùng phải thuộc policy "UserAccess"
        /// </summary>
        [HttpGet("user-access")]
        // [Authorize(Policy = "UserAccess")] // Sử dụng policy đã định nghĩa trong AuthServicesInstaller
        public IActionResult GetUserDataWithPolicy()
        {
            return Ok(new { Message = "Dữ liệu này dành cho người dùng có quyền 'UserAccess'." });
        }
    }
}