using System.Diagnostics;

namespace HelpDesk.Api.Middleware;

public class RequestTrackingMiddleware : IMiddleware
{
    private readonly ILogger<RequestTrackingMiddleware> _logger;

    public RequestTrackingMiddleware(ILogger<RequestTrackingMiddleware> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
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
            await next(context);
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

