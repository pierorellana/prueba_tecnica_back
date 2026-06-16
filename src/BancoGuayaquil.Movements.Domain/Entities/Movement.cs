using BancoGuayaquil.Movements.Domain.Enums;

namespace BancoGuayaquil.Movements.Domain.Entities;

public sealed class Movement
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public MovementType Type { get; set; }

    public string PersonName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Reference { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "USD";

    public MovementStatus Status { get; set; }

    public DateTime TransactionDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Category { get; set; } = string.Empty;

    public MovementChannel Channel { get; set; }
}
