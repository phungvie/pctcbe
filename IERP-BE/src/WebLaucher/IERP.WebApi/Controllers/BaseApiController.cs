using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Web;
using IERP.Application.Dtos.Respose;
using IERP.Application.Dtos.Shared;
using IERP.Common.Enums;
using IERP.Common.Exceptions;

namespace IERP.WebApi.Controllers
{
    [EnableCors("CorsPolicy")]
    public class BaseApiController : ControllerBase
    {
        protected BadRequestObjectResult BadRequest(string message, AppErrorCode code)
        {
            return BadRequest(
                new BaseResponse
                {
                    IsSuccess = true,
                    Error = new Error(message, code)
                });
        }

        protected FileResult AttachmentResult(FileDescription file)
        {
            var fileName = Path.GetFileName(file.FileName);
            // We can have record in database, but no actual file in file storage
            if (file.Data == null)
            {
                throw new BusinessException("File doesn't exits", AppErrorCode.FILE_NOT_EXIST);
            }

            var contentDisposition = new ContentDisposition
            {
                FileName = HttpUtility.UrlEncode(fileName),
                Inline = false
            };

            Response.Headers.Add("IERP-Content-Disposition", contentDisposition.ToString());
            return File(file.Data, file.ContentType, fileName);
        }
    }
}
