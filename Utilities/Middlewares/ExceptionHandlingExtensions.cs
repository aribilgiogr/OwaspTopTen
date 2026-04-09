using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System.Linq;

namespace Utilities.Middlewares
{
    public static class ExceptionHandlingExtensions
    {
        public static IApplicationBuilder UseSecurityExceptionHandler(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (!env.IsDevelopment())
            {
                app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            return app;
        }
    }
}
