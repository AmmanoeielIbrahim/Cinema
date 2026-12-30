using Cinema.API.Extensions;
using Cinema.Persistence.Data;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;

namespace Cinema.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateBootstrapLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                builder.Host.UseSerilog((context, services, configuration) => configuration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext());

                builder.Services.AddControllers();
                builder.Services.AddOpenApi(options =>
                {
                    options.AddDocumentTransformer((document, context, cancellationToken) =>
                    {
                        document.Components ??= new OpenApiComponents();
                        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT",
                            Description = "Enter your JWT token"
                        };

                        document.Security ??= [];
                        document.Security.Add(new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                        });

                        return Task.CompletedTask;
                    });
                });
                builder.Services.AddPersistence(builder.Configuration);
                builder.Services.AddHangfireServices(builder.Configuration);
                builder.Services.AddIdentityAndAuth(builder.Configuration);
                builder.Services.AddApplicationServices(builder.Configuration);

                var app = builder.Build();

                using (var scope = app.Services.CreateScope())
                {
                    var dataSeeding = scope.ServiceProvider.GetRequiredService<DataSeeding>();
                    await dataSeeding.Seeding();
                    // Seed fake data for testing
                    if (app.Environment.IsDevelopment())
                    {
                        //var bogusSeeder = scope.ServiceProvider.GetRequiredService<BogusDataSeeder>();
                        //await bogusSeeder.SeedAsync();
                    }
                }

                if (app.Environment.IsDevelopment())
                {
                    app.MapOpenApi();
                    app.MapScalarApiReference(options =>
                    {
                        options.AddPreferredSecuritySchemes("Bearer")
                               .EnablePersistentAuthentication();
                    });
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                app.UseMiddleware<GlobalExceptionMiddleware>();
                app.UseSerilogRequestLogging();
                app.UseRateLimiter();
                app.UseAuthentication();
                app.UseAuthorization();
                app.UseHangfireJobs();
                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }
    }
}