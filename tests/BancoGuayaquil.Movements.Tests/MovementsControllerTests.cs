using BancoGuayaquil.Movements.Api.Controllers;
using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Application.Exceptions;
using BancoGuayaquil.Movements.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BancoGuayaquil.Movements.Tests;

public sealed class MovementsControllerTests
{
    [Fact]
    public async Task GetMovements_ReturnsOkWithWrappedPagedData()
    {
        var service = new FakeMovementService
        {
            GetMovementsHandler = (_, _) => Task.FromResult(new PaginatedResponseDto<MovementDto>
            {
                Items =
                [
                    new MovementDto
                    {
                        Id = Guid.NewGuid(),
                        Type = "Credit",
                        PersonName = "Maria Torres",
                        Description = "Transferencia recibida",
                        Reference = "REF-001",
                        Amount = 10m,
                        Currency = "USD",
                        Status = "Cobrado",
                        TransactionDate = DateTime.UtcNow,
                        Category = "Transferencias",
                        Channel = "Mobile"
                    }
                ],
                Page = 1,
                PageSize = 30,
                TotalItems = 1,
                TotalPages = 1
            })
        };
        var controller = new MovementsController(service);

        var actionResult = await controller.GetMovements(new MovementQueryRequestDto(), CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<ApiResponseDto<PaginatedResponseDto<MovementDto>>>(okResult.Value);
        Assert.NotNull(response.Data);
        Assert.Null(response.Error);
        Assert.Single(response.Data.Items);
    }

    [Fact]
    public async Task GetMovement_ReturnsOkWithWrappedDetail_WhenMovementExists()
    {
        var movementId = Guid.NewGuid();
        var service = new FakeMovementService
        {
            GetMovementByIdHandler = (_, _) => Task.FromResult(new MovementDetailDto
            {
                Id = movementId,
                AccountId = Guid.NewGuid(),
                Type = "Debit",
                PersonName = "Carlos Mendoza",
                Description = "Compra en comercio afiliado",
                Reference = "REF-DETAIL",
                Amount = -20m,
                Currency = "USD",
                Status = "Cobrado",
                TransactionDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Category = "Compras",
                Channel = "Web"
            })
        };
        var controller = new MovementsController(service);

        var actionResult = await controller.GetMovement(movementId, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<ApiResponseDto<MovementDetailDto>>(okResult.Value);
        Assert.NotNull(response.Data);
        Assert.Equal(movementId, response.Data.Id);
    }

    [Fact]
    public async Task GetMovement_ReturnsNotFound_WhenMovementDoesNotExist()
    {
        var service = new FakeMovementService
        {
            GetMovementByIdHandler = (_, _) => throw new NotFoundException("Movement was not found.")
        };
        var controller = new MovementsController(service);

        var actionResult = await controller.GetMovement(Guid.NewGuid(), CancellationToken.None);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        var response = Assert.IsType<ApiResponseDto<object>>(notFoundResult.Value);
        Assert.Null(response.Data);
        Assert.Equal("Movement was not found.", response.Error);
    }

    private sealed class FakeMovementService : IMovementService
    {
        public Func<MovementQueryRequestDto, CancellationToken, Task<PaginatedResponseDto<MovementDto>>>? GetMovementsHandler { get; init; }

        public Func<Guid, CancellationToken, Task<MovementDetailDto>>? GetMovementByIdHandler { get; init; }

        public Task<PaginatedResponseDto<MovementDto>> GetMovementsAsync(
            MovementQueryRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return GetMovementsHandler?.Invoke(request, cancellationToken)
                ?? throw new NotImplementedException();
        }

        public Task<MovementDetailDto> GetMovementByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return GetMovementByIdHandler?.Invoke(id, cancellationToken)
                ?? throw new NotImplementedException();
        }
    }
}
