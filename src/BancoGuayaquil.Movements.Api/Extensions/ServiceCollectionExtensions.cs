using System.Reflection;
using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Application.Interfaces;
using BancoGuayaquil.Movements.Application.Services;
using BancoGuayaquil.Movements.Infrastructure.Data;
using BancoGuayaquil.Movements.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BancoGuayaquil.Movements.Api.Extensions;

public static class ServiceCollectionExtensions
{
    private const string DevelopmentCorsPolicy = "DevelopmentCors";

    public static IServiceCollection AddMovementApi(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(item => item.Value?.Errors.Count > 0)
                        .ToDictionary(
                            item => item.Key,
                            item => item.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

                    return new BadRequestObjectResult(ApiResponseDto<object>.Failure(errors));
                };
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Banco Guayaquil Movements API",
                Version = "v1",
                Description = "API REST para consultar movimientos de cuenta."
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        services.AddCors(options =>
        {
            options.AddPolicy(DevelopmentCorsPolicy, policy =>
            {
                var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                    ?? ["http://localhost:3000", "http://localhost:5173"];

                policy
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services.AddDbContext<AppDbContext>(options =>
        {
            var provider = configuration.GetValue<string>("Database:Provider") ?? "InMemory";

            if (string.Equals(provider, "SQLite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
                return;
            }

            options.UseInMemoryDatabase("BancoGuayaquilMovementsDb");
        });

        services.AddScoped<IMovementRepository, MovementRepository>();
        services.AddScoped<IMovementService, MovementService>();

        return services;
    }

    public static string DevelopmentCorsPolicyName => DevelopmentCorsPolicy;
}
