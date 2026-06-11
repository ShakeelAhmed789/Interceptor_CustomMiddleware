using System.Diagnostics;

namespace Interceptor_CustomMiddleware.Middleware
{
    public class ResponseInterceptorMiddleware
    {

        private readonly RequestDelegate _next;

        public ResponseInterceptorMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(
            HttpContext context)
        {
            var stopwatch =
                Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                stopwatch.Stop();

                var endpoint =
                    context.GetEndpoint();

                context.Response.Headers["Action-Name"] =
                    endpoint?.DisplayName
                    ?? "Unknown";

                context.Response.Headers["HTTP-Method"] =
                    context.Request.Method;

                context.Response.Headers["HTTP-Scheme"] =
                    context.Request.Scheme;

                context.Response.Headers["Host"] =
                    context.Request.Host.Host;

                context.Response.Headers["Port"] =
                    context.Request.Host.Port?
                    .ToString()
                    ?? "Default";

                context.Response.Headers["Execution-Time"] =
                    $"{stopwatch.ElapsedMilliseconds} ms";

                context.Response.Headers["Server-DateTime"] =
                    DateTime.Now
                    .ToString(
                        "yyyy-MM-dd HH:mm:ss");

                return Task.CompletedTask;
            });

            await _next(context);
        }

    }
}

