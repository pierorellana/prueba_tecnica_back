using BancoGuayaquil.Movements.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMovementApi(builder.Configuration);

var app = builder.Build();

await app.UseMovementApiAsync();
await app.RunAsync();

public partial class Program;
