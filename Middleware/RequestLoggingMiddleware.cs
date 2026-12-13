using System.Diagnostics;

namespace UserManagement.Api;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            await next(context);
        }
        finally
        {
            timer.Stop();
            // Log method, matched route pattern, status, and duration — no bodies or credentials.
            var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText
                ?? "(unmatched)";
            logger.LogInformation(
                "{Method} {Route} responded {StatusCode} in {ElapsedMs} ms",
                context.Request.Method, route, context.Response.StatusCode,
                timer.ElapsedMilliseconds);
        }
    }
}
