using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace API.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestPath = context.Request.Path;
            var requestMethod = context.Request.Method;

            try
            {
                await _next(context);
                stopwatch.Stop();

                var statusCode = context.Response.StatusCode;
                var elapsedMs = stopwatch.ElapsedMilliseconds;

                if (statusCode >= 400)
                {
                    _logger.LogWarning("HTTP {Method} {Path} responded {StatusCode} in {Elapsed}ms", 
                        requestMethod, requestPath, statusCode, elapsedMs);
                }
                else
                {
                    _logger.LogInformation("HTTP {Method} {Path} responded {StatusCode} in {Elapsed}ms", 
                        requestMethod, requestPath, statusCode, elapsedMs);
                }
            }
            catch (System.Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "HTTP {Method} {Path} failed after {Elapsed}ms", 
                    requestMethod, requestPath, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }
}
