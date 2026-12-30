using Cinema.Services.Implementation;
using Cinema.Services.Mappers;
using Cinema.ServicesAbstraction.Abstractions;
using Cinema.ServicesAbstraction.Abstractions.Email;
using Cinema.Shared.Setting;
using Cinema.Shared.Validators.User;
using FluentValidation;
using Resend;

namespace Cinema.API.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();
            services.AddHttpContextAccessor();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
                options.InstanceName = "Cinema:";
            });

            // Options
            services.Configure<JWT>(configuration.GetSection("JWT"));
            services.Configure<Admin>(configuration.GetSection("Admin"));
            services.Configure<ResendMailing>(configuration.GetSection("Resend"));
            services.Configure<PaymobSettings>(configuration.GetSection("Paymob"));

            // External Clients
            var apiKey = configuration["Resend:ApiKey"];
            services.AddResend(options => { options.ApiToken = apiKey!; });
            services.AddHttpClient<IPaymentServices, PaymentServices>();

            // Email & OTP
            services.AddSingleton<IEmailTemplateService, HandlebarsTemplateService>();
            services.AddScoped<IEmailService, ResendEmailService>();
            services.AddScoped<IOtpService, OtpService>();

            // Domain Services
            services.AddScoped<IFileServices, FileServices>();
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<IMovieServices, MovieServices>();
            services.AddScoped<IHallServices, HallServices>();
            services.AddScoped<ISeatServices, SeatServices>();
            services.AddScoped<IShowtimeServices, ShowtimeServices>();
            services.AddScoped<IBookingServices, BookingServices>();
            services.AddScoped<ITicketServices, TicketServices>();
            services.AddScoped<IReviewServices, ReviewServices>();
            services.AddScoped<IDashboardServices, DashboardServices>();
            services.AddScoped<ICleanupJobService, CleanupJobService>();

            // Mappers
            services.AddScoped<UserMappers>();
            services.AddScoped<MovieMappers>();
            services.AddScoped<HallMappers>();
            services.AddScoped<SeatMappers>();
            services.AddScoped<ShowtimeMappers>();
            services.AddScoped<TicketMappers>();
            services.AddScoped<ReviewMappers>();

            // Validators
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

            return services;
        }
    }
}