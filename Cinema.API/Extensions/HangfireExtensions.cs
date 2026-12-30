using Cinema.API.Filters;
using Cinema.ServicesAbstraction.Abstractions;
using Hangfire;

namespace Cinema.API.Extensions
{
    public static class HangfireExtensions
    {
        public static IServiceCollection AddHangfireServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(config =>
            {
                config.UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddHangfireServer();

            return services;
        }

        public static WebApplication UseHangfireJobs(this WebApplication app)
        {
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = [new HangfireAdminAuthorizationFilter(app.Environment)]
            });

            RecurringJob.AddOrUpdate<ICleanupJobService>(
                "cleanup-expired-bookings",
                job => job.CleanupExpiredBookingsAsync(CancellationToken.None),
                Cron.MinuteInterval(10));

            RecurringJob.AddOrUpdate<ICleanupJobService>(
                "cleanup-expired-refresh-tokens",
                job => job.CleanupExpiredRefreshTokensAsync(CancellationToken.None),
                Cron.Daily);

            return app;
        }
    }
}