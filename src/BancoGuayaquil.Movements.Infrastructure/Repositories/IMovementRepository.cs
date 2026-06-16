using BancoGuayaquil.Movements.Domain.Entities;

namespace BancoGuayaquil.Movements.Infrastructure.Repositories;

public interface IMovementRepository
{
    Task<(IReadOnlyCollection<Movement> Items, int TotalCount)> GetPagedAsync(
        MovementQueryFilter filter,
        CancellationToken cancellationToken = default);

    Task<Movement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
