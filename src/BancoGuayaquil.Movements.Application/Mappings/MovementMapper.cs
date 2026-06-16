using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Domain.Entities;

namespace BancoGuayaquil.Movements.Application.Mappings;

public static class MovementMapper
{
    public static MovementDto ToDto(Movement movement)
    {
        return new MovementDto
        {
            Id = movement.Id,
            Type = movement.Type.ToString(),
            PersonName = movement.PersonName,
            Description = movement.Description,
            Reference = movement.Reference,
            Amount = movement.Amount,
            Currency = movement.Currency,
            Status = movement.Status.ToString(),
            TransactionDate = movement.TransactionDate,
            Category = movement.Category,
            Channel = movement.Channel.ToString()
        };
    }

    public static MovementDetailDto ToDetailDto(Movement movement)
    {
        return new MovementDetailDto
        {
            Id = movement.Id,
            AccountId = movement.AccountId,
            Type = movement.Type.ToString(),
            PersonName = movement.PersonName,
            Description = movement.Description,
            Reference = movement.Reference,
            Amount = movement.Amount,
            Currency = movement.Currency,
            Status = movement.Status.ToString(),
            TransactionDate = movement.TransactionDate,
            CreatedAt = movement.CreatedAt,
            Category = movement.Category,
            Channel = movement.Channel.ToString()
        };
    }
}
