using Cinema.Core.Abstractions;
using Cinema.Core.Models;
using Cinema.Core.Repos;
using Cinema.Persistence.Data;
using Cinema.Persistence.Implementation;
using Cinema.Services.Implementation;
using Cinema.Services.Mappers;
using Cinema.ServicesAbstraction.Abstractions;
using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Setting;
using Cinema.Shared.Validators.User;
using FluentValidation;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Resend;
using Scalar.AspNetCore;
using System.Text;
using System.Threading.RateLimiting;

namespace Cinema.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddMemoryCache();
            builder.Services.AddDbContext<ApplicationDbContext>(e =>
            e.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddHangfire(config =>
            {
                config.UseSqlServerStorage(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                );
            });
            builder.Services.AddHangfireServer();
            builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
            {
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;

                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                options.Lockout.AllowedForNewUsers = true;
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
            builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
            builder.Services.Configure<Admin>(builder.Configuration.GetSection("Admin"));
            builder.Services.Configure<ResendMailing>(builder.Configuration.GetSection("Resend"));
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration.GetRequiredSection("JWT")["Issuer"],
                    ValidAudience = builder.Configuration.GetRequiredSection("JWT")["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetRequiredSection("JWT")["SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("LoginPolicy", httpContext =>
                {
                    var ip = httpContext.Connection.RemoteIpAddress;
                    return RateLimitPartition.GetFixedWindowLimiter(ip?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(60),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        });
                });
            });
            builder.Services.AddAuthorization();
            var apiKey = builder.Configuration["Resend:ApiKey"];
            builder.Services.AddResend(options => { options.ApiToken = apiKey!; });
            builder.Services.AddSingleton<IEmailTemplateService, HandlebarsTemplateService>();
            builder.Services.AddScoped<IEmailService, ResendEmailService>();
            builder.Services.AddScoped<IOtpService, OtpService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
            builder.Services.AddScoped<IDashboardRepo, DashboardRepo>();
            builder.Services.AddScoped<IReviewRepo, ReviewRepo>();
            builder.Services.AddScoped<IShowtimeRepo, ShowtimeRepo>();
            builder.Services.AddScoped<IFileServices, FileServices>();
            builder.Services.AddScoped<IUserServices, UserServices>();
            builder.Services.AddScoped<IMovieServices, MovieServices>();
            builder.Services.AddScoped<IHallServices, HallServices>();
            builder.Services.AddScoped<ISeatServices, SeatServices>();
            builder.Services.AddScoped<IShowtimeServices, ShowtimeServices>();
            builder.Services.AddScoped<IBookingServices, BookingServices>();
            builder.Services.AddScoped<ITicketServices, TicketServices>();
            builder.Services.AddScoped<IReviewServices, ReviewServices>();
            builder.Services.AddScoped<DataSeeding>();
            builder.Services.AddScoped<UserMappers>();
            builder.Services.AddScoped<MovieMappers>();
            builder.Services.AddScoped<HallMappers>();
            builder.Services.AddScoped<SeatMappers>();
            builder.Services.AddScoped<ShowtimeMappers>();
            builder.Services.AddScoped<TicketMappers>();
            builder.Services.AddScoped<ReviewMappers>();
            builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

            #endregion Services

            var app = builder.Build();

            #region Create Scope

            using (var scope = app.Services.CreateScope())
            {
                var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<DataSeeding>();
                await objectOfDataSeeding.Seeding();
            }

            #endregion Create Scope

            #region Pipelines

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseHangfireDashboard();
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            #endregion Pipelines

            app.Run();
        }
    }
}