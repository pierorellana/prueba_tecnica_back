using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Application.Exceptions;
using BancoGuayaquil.Movements.Application.Services;
using BancoGuayaquil.Movements.Domain.Entities;
using BancoGuayaquil.Movements.Domain.Enums;
using BancoGuayaquil.Movements.Infrastructure.Data;
using BancoGuayaquil.Movements.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BancoGuayaquil.Movements.Tests;

public sealed class MovementServiceTests
{
    [Fact]
    public async Task GetMovementsAsync_ReturnsPagedMovements()
    {
        await using var context = CreateContext();
        await AddMovementsAsync(context, CreateMovement("REF-001"), CreateMovement("REF-002"), CreateMovement("REF-003"));
        var service = CreateService(context);

        var result = await service.GetMovementsAsync(new MovementQueryRequestDto { Page = 1, PageSize = 2 });

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(3, result.TotalItems);
        Assert.Equal(2, result.TotalPages);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public async Task GetMovementsAsync_FiltersByDateRange()
    {
        await using var context = CreateContext();
        var now = DateTime.UtcNow;
        await AddMovementsAsync(
            context,
            CreateMovement("REF-OLD", transactionDate: now.AddDays(-20)),
            CreateMovement("REF-IN-RANGE", transactionDate: now.AddDays(-5)));
        var service = CreateService(context);

        var result = await service.GetMovementsAsync(new MovementQueryRequestDto
        {
            Page = 1,
            PageSize = 10,
            FromDate = now.AddDays(-7).ToString("yyyy-MM-dd"),
            ToDate = now.ToString("yyyy-MM-dd")
        });

        var movement = Assert.Single(result.Items);
        Assert.Equal("REF-IN-RANGE", movement.Reference);
    }

    [Fact]
    public async Task GetMovementsAsync_SearchesByText()
    {
        await using var context = CreateContext();
        await AddMovementsAsync(
            context,
            CreateMovement("REF-001", personName: "Maria Torres", description: "Pago universidad"),
            CreateMovement("REF-002", personName: "Carlos Vera", description: "Compra supermercado"));
        var service = CreateService(context);

        var result = await service.GetMovementsAsync(new MovementQueryRequestDto
        {
            Page = 1,
            PageSize = 10,
            Search = "universidad"
        });

        var movement = Assert.Single(result.Items);
        Assert.Equal("REF-001", movement.Reference);
    }

    [Fact]
    public async Task GetMovementByIdAsync_ReturnsDetail_WhenMovementExists()
    {
        await using var context = CreateContext();
        var movement = CreateMovement("REF-DETAIL");
        await AddMovementsAsync(context, movement);
        var service = CreateService(context);

        var result = await service.GetMovementByIdAsync(movement.Id);

        Assert.Equal(movement.Id, result.Id);
        Assert.Equal(movement.AccountId, result.AccountId);
        Assert.Equal("REF-DETAIL", result.Reference);
    }

    [Fact]
    public async Task GetMovementByIdAsync_ThrowsNotFound_WhenMovementDoesNotExist()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetMovementByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetMovementsAsync_ThrowsValidation_WhenPageSizeExceedsMaximum()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.GetMovementsAsync(new MovementQueryRequestDto { Page = 1, PageSize = 101 }));
    }

    private static MovementService CreateService(AppDbContext context)
    {
        return new MovementService(new MovementRepository(context));
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task AddMovementsAsync(AppDbContext context, params Movement[] movements)
    {
        await context.Movements.AddRangeAsync(movements);
        await context.SaveChangesAsync();
    }

    private static Movement CreateMovement(
        string reference,
        string personName = "Maria Fernanda Torres",
        string description = "Transferencia recibida",
        DateTime? transactionDate = null)
    {
        var date = transactionDate ?? DateTime.UtcNow.AddDays(-1);

        return new Movement
        {
            Id = Guid.NewGuid(),
            AccountId = Guid.NewGuid(),
            Type = MovementType.Credit,
            PersonName = personName,
            Description = description,
            Reference = reference,
            Amount = 125.50m,
            Currency = "USD",
            Status = MovementStatus.Cobrado,
            TransactionDate = date,
            CreatedAt = date.AddMinutes(2),
            Category = "Transferencias",
            Channel = MovementChannel.Mobile
        };
    }
}
