using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Errors;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message); // ده اللي Serilog هيسجله في الملفات

                context.Response.ContentType = "application/json";

                // هنا الذكاء: بنحدد كود الخطأ بناءً على نوع الـ Exception
                var statusCode = (int)HttpStatusCode.InternalServerError;

                switch (ex)
                {
                    case Domain.Exceptions.NotFoundException:
                        statusCode = (int)HttpStatusCode.NotFound; // 404
                        break;
                    case BadRequestException:
                        statusCode = (int)HttpStatusCode.BadRequest; // 400
                        break;
                    case UnauthorizedException:
                        statusCode = (int)HttpStatusCode.Unauthorized; // 401
                        break;
                    case ForbiddenException:
                        statusCode = (int)HttpStatusCode.Forbidden; // 403
                        break;
                    case InternalServerException:
                        statusCode = (int)HttpStatusCode.InternalServerError; // 500
                        break;
                }

                context.Response.StatusCode = statusCode;

                var correlationId = context.Response.Headers["X-Correlation-ID"].FirstOrDefault();

                var response = new ErrorDetails
                {
                    StatusCode = statusCode,
                    Message = ex.Message,
                    Details = ex.StackTrace?.ToString() + " || Inner: " + ex.InnerException?.Message,
                    CorrelationId = correlationId
                };

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
        }
    }
}