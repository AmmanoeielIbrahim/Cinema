using Cinema.API.Extensions;
using Cinema.Persistence.Data;
using Scalar.AspNetCore;

namespace Cinema.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddPersistence(builder.Configuration);
            builder.Services.AddHangfireServices(builder.Configuration);
            builder.Services.AddIdentityAndAuth(builder.Configuration);
            builder.Services.AddApplicationServices(builder.Configuration);

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dataSeeding = scope.ServiceProvider.GetRequiredService<DataSeeding>();
                await dataSeeding.Seeding();
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseHangfireJobs();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}