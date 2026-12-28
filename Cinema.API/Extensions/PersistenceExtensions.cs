using Cinema.Core.Abstractions;
using Cinema.Core.Repos;
using Cinema.Persistence.Data;
using Cinema.Persistence.Implementation;
using Microsoft.EntityFrameworkCore;

namespace Cinema.API.Extensions
{
    public static class PersistenceExtensions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(e =>
                e.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
            services.AddScoped<IDashboardRepo, DashboardRepo>();
            services.AddScoped<IReviewRepo, ReviewRepo>();
            services.AddScoped<IShowtimeRepo, ShowtimeRepo>();
            services.AddScoped<ITicketRepo, TicketRepo>();
            services.AddScoped<DataSeeding>();
            services.AddScoped<BogusDataSeeder>();

            return services;
        }
    }
}