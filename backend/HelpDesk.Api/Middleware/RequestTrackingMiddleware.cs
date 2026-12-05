using System.Diagnostics;

namespace HelpDesk.Api.Middleware;

public class RequestTrackingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTrackingMiddleware> _logger;

    public RequestTrackingMiddleware(RequestDelegate next, ILogger<RequestTrackingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.TraceIdentifier;

        context.Response.Headers["X-Request-Id"] = requestId;

        // Register callback before the response starts
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();

            context.Response.Headers["X-Response-Time"] = $"{stopwatch.ElapsedMilliseconds}ms";

            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            _logger.LogInformation(
                $"HTTP {context.Request.Method} {context.Request.Path} responded {context.Response.StatusCode} " +
                $"in {stopwatch.ElapsedMilliseconds}ms. RequestId: {requestId}"
            );
        }
    }
}

public static class RequestTrackingMiddlewareExtension
{
    public static IApplicationBuilder UseRequestTrackingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestTrackingMiddleware>();
    }
}

