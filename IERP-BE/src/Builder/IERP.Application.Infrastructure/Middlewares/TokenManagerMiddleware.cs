using Microsoft.AspNetCore.Http;
using System.Net;
using IERP.Application.Interfaces.Internal;

namespace IERP.Application.Infrastructure.Middlewares
{
    public class TokenManagerMiddleware : IMiddleware
    {
        private readonly ITokenManager _tokenService;

        public TokenManagerMiddleware(ITokenManager tokenService)
        {
            _tokenService = tokenService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (await _tokenService.IsCurrentActiveToken())
            {
                await next(context);
                return;
            }
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        }
    }
}
