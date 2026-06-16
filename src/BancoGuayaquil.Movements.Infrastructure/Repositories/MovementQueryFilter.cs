namespace BancoGuayaquil.Movements.Infrastructure.Repositories;

public sealed class MovementQueryFilter
{
    public int Page { get; init; }

    public int PageSize { get; init; }

    public DateTime MinimumTransactionDate { get; init; }

    public DateTime? FromDate { get; init; }

    public DateTime? ToDate { get; init; }

    public string? Search { get; init; }
}
