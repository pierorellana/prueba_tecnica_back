using BancoGuayaquil.Movements.Domain.Entities;
using BancoGuayaquil.Movements.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoGuayaquil.Movements.Infrastructure.Repositories;

public sealed class MovementRepository(AppDbContext context) : IMovementRepository
{
    public async Task<(IReadOnlyCollection<Movement> Items, int TotalCount)> GetPagedAsync(
        MovementQueryFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = context.Movements
            .AsNoTracking()
            .Where(item => item.TransactionDate >= filter.MinimumTransactionDate);

        if (filter.FromDate.HasValue)
        {
            query = query.Where(item => item.TransactionDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(item => item.TransactionDate <= filter.ToDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLowerInvariant();

            query = query.Where(item =>
                item.PersonName.ToLower().Contains(search) ||
                item.Description.ToLower().Contains(search) ||
                item.Reference.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var skip = (filter.Page - 1) * filter.PageSize;

        var items = await query
            .OrderByDescending(item => item.TransactionDate)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Movement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Movements
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }
}
