using Cinema.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Cinema.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services

            builder.Services.AddOpenApi();
            builder.Services.AddDbContext<ApplicationDbContext>(e =>
            e.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            #endregion Services

            var app = builder.Build();

            #region Pipelines

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            #endregion Pipelines

            app.Run();
        }
    }
}