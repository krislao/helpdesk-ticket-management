using HelpDesk.Api.Middleware;

namespace HelpDesk.Api.Extensions;

public static class RequestTrackingMiddlewareExtension
{
    public static IApplicationBuilder UseRequestTrackingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestTrackingMiddleware>();
    }
}
