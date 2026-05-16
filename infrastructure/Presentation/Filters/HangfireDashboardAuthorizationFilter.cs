using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http;
using System.Diagnostics.CodeAnalysis;

namespace Presentation.Filters
{
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // Allow all requests in development (optional, but safer to restrict even in dev for enterprise)
            // if (httpContext.RequestServices.GetService<IWebHostEnvironment>().IsDevelopment()) return true;

            // Check if user is authenticated and is an Admin
            return httpContext.User.Identity?.IsAuthenticated == true && 
                   httpContext.User.IsInRole("Admin");
        }
    }
}
