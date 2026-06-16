using BancoGuayaquil.Movements.Api.Middlewares;
using BancoGuayaquil.Movements.Infrastructure.Data;

namespace BancoGuayaquil.Movements.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static async Task<WebApplication> UseMovementApiAsync(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors(ServiceCollectionExtensions.DevelopmentCorsPolicyName);
        app.MapControllers();

        await SeedDatabaseAsync(app);

        return app;
    }

    private static async Task SeedDatabaseAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        await DataSeeder.SeedAsync(context);
    }
}
