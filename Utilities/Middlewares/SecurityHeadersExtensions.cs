using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Utilities.Middlewares
{
    public static class SecurityHeadersExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Append("Content-Security-Policy", "default-src 'self';");
                context.Response.Headers.Append("X-Frame-Options", "DENY"); 
                context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
                context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
                await next(); 
            });
            return app;
        }
    }
}
