namespace BancoGuayaquil.Movements.Application.DTOs;

public sealed class MovementDto
{
    public Guid Id { get; init; }

    public string Type { get; init; } = string.Empty;

    public string PersonName { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Reference { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTime TransactionDate { get; init; }

    public string Category { get; init; } = string.Empty;

    public string Channel { get; init; } = string.Empty;
}
