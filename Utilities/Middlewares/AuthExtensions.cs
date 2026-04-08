using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Middlewares
{
    public static class AuthExtensions
    {
        public static IServiceCollection AddSecurityAuth(this IServiceCollection services)
        {
            // Add authentication services here
            services.AddAuthentication(options =>
            {
                // Configure authentication options here
            });

            services.AddAuthorization(options =>
            {
                // Configure authorization options here
            });

            return services;
        }

        public static IApplicationBuilder UseSecurityAuth(this IApplicationBuilder app)
        {
            app.UseAuthentication();
            app.UseAuthorization();
            return app;
        }
    }
}
