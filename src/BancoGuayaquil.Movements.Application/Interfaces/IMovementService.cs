using BancoGuayaquil.Movements.Application.DTOs;

namespace BancoGuayaquil.Movements.Application.Interfaces;

public interface IMovementService
{
    Task<PaginatedResponseDto<MovementDto>> GetMovementsAsync(
        MovementQueryRequestDto request,
        CancellationToken cancellationToken = default);

    Task<MovementDetailDto> GetMovementByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
