using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Net;
using IERP.Application.Dtos.Respose;
using IERP.Common.Enums;
using IERP.Common.Exceptions;

namespace IERP.Application.Infrastructure.Filters
{
    public class HttpGlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<HttpGlobalExceptionFilter> logger;

        public HttpGlobalExceptionFilter(ILogger<HttpGlobalExceptionFilter> logger)
        {
            this.logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;

            logger.LogError(new EventId(context.Exception.HResult), exception, exception.Message);

            BaseResponse<bool?> apiErrorResult;

            if (exception.GetType() == typeof(BusinessException) || exception.GetType().BaseType == typeof(BusinessException))
            {
                apiErrorResult = new BaseResponse<bool?>(new Error(((BusinessException)exception).Message, ((BusinessException)exception).ErrorCode, ((BusinessException)exception).ErrorData));

                context.Result = new BadRequestObjectResult(apiErrorResult);

                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
            }
            else if (exception.GetType() == typeof(TokenExpireException))
            {
                apiErrorResult = new BaseResponse<bool?>(new Error(((TokenExpireException)exception).Message, AppErrorCode.TOKEN_EXPIRED));
                context.Result = new BadRequestObjectResult(apiErrorResult);
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
            }
            else
            {
                apiErrorResult = new BaseResponse<bool?>(new Error(context.Exception.Message, AppErrorCode.INTERNAL_SERVER_ERROR));
                context.Result = new BadRequestObjectResult(apiErrorResult);
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
            }
            context.ExceptionHandled = true;
        }
    }
}
