using Microsoft.AspNetCore.Http;
using IERP.Application.Interfaces.Internal;

namespace IERP.Application.Infrastructure.Middlewares
{
    public class WebSocketsMiddleware : IMiddleware
    {
        private readonly ITokenManager _tokenService;

        private readonly RequestDelegate _next;

        public WebSocketsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var request = context.Request;

            if (request.Path.StartsWithSegments("/notify", StringComparison.OrdinalIgnoreCase) &&
                request.Query.TryGetValue("access_token", out var accessToken))
            {
                request.Headers.Add("Authorization", $"Bearer {accessToken}");
            }

            await _next(context);
        }
    }
}
