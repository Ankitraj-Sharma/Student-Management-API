using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace StudentManagementApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred in the API pipeline: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = exception switch
            {
                InvalidOperationException => HttpStatusCode.Conflict,      // 409 Conflict
                ArgumentException => HttpStatusCode.BadRequest,            // 400 Bad Request
                KeyNotFoundException => HttpStatusCode.NotFound,           // 404 Not Found
                _ => HttpStatusCode.InternalServerError                    // 500 Server Error
            };

            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                status = context.Response.StatusCode,
                title = statusCode.ToString(),
                message = exception.Message,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path.Value
            };

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, jsonOptions));
        }
    }
}
