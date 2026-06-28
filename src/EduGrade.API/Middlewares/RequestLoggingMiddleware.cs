using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EduGrade.API.Middlewares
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
            _logger.LogInformation("HTTP Request Started: {Method} {Path}", request.Method, request.Path);

            await _next(context);

            stopwatch.Stop();
            var response = context.Response;
            _logger.LogInformation("HTTP Request Finished: {Method} {Path} responded {StatusCode} in {ElapsedMs}ms", 
                request.Method, request.Path, response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
