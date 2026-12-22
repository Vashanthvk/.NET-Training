using System.Diagnostics;
using EmployeeManagement.Api.Services;

namespace EmployeeManagement.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IApplicationInfo _applicationInfo;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        IApplicationInfo applicationInfo)
    {
        _next = next;
        _logger = logger;
        _applicationInfo = applicationInfo;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IRequestIdGenerator requestIdGenerator)
    {
        string requestId = requestIdGenerator.CreateRequestId();
        Stopwatch stopwatch = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Request-Id"] = requestId;
            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            _logger.LogInformation(
                "{ApplicationName} in {Environment}: {RequestMethod} {RequestPath} returned {StatusCode} in {ElapsedMilliseconds} ms; request {RequestId}",
                _applicationInfo.Name,
                _applicationInfo.Environment,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                requestId);
        }
    }
}