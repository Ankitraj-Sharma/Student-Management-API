using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace StudentManagementApi.Middleware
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
            var request = context.Request;

            // Log incoming request
            _logger.LogInformation("Incoming Request: {Method} {Path} from {IP}", 
                request.Method, request.Path, context.Connection.RemoteIpAddress);

            // Hook into response completion to attach custom middleware headers
            context.Response.OnStarting(() =>
            {
                stopwatch.Stop();
                context.Response.Headers["X-Response-Time-ms"] = stopwatch.ElapsedMilliseconds.ToString();
                context.Response.Headers["X-API-Middleware"] = "StudentManagement-LoggingPipeline";
                return Task.CompletedTask;
            });

            await _next(context);

            stopwatch.Stop();
            _logger.LogInformation("Completed Request: {Method} {Path} -> Status {StatusCode} in {ElapsedMs}ms",
                request.Method, request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
