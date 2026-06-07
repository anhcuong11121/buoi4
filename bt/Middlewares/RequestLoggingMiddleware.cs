using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;

namespace bt.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var method = context.Request.Method;
            var path = context.Request.Path + context.Request.QueryString;
            Console.WriteLine($"[{now}] Method: {method} - Path: {path}");

            // Basic blocking for invalid Book/Detail id
            if (context.Request.Path.StartsWithSegments(new PathString("/Book/Detail"), out var remaining))
            {
                var seg = remaining.Value?.Trim('/');
                if (int.TryParse(seg, out var id))
                {
                    if (id <= 0)
                    {
                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync("Book id không hợp lệ");
                        Console.WriteLine("Status Code: 400");
                        return;
                    }
                }
            }

            await _next(context);

            Console.WriteLine($"Status Code: {context.Response.StatusCode}");
        }
    }
}
