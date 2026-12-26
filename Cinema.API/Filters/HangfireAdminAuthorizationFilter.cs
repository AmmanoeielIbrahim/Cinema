using Hangfire.Dashboard;

namespace Cinema.API.Filters
{
    public sealed class HangfireAdminAuthorizationFilter(IWebHostEnvironment environment) : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            if (environment.IsDevelopment())
                return true;

            var httpContext = context.GetHttpContext();
            return httpContext.User.Identity?.IsAuthenticated == true
                && httpContext.User.IsInRole("Admin");
        }
    }
}
