using Microsoft.EntityFrameworkCore;
using TradeBlotter.API.Data;
using TradeBlotter.API.Services;

namespace TradeBlotter.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            var connectionString = builder.Configuration.GetConnectionString("TradeDb")
                ?? throw new InvalidOperationException("Connection string 'TradeDb' is missing.");

            builder.Services.AddDbContext<TradeDbContext>(options =>
                 options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ITradeService, TradeService>();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "TradeBlotter API v1");
                });

            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
