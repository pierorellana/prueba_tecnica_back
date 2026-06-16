using BancoGuayaquil.Movements.Domain.Entities;
using BancoGuayaquil.Movements.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BancoGuayaquil.Movements.Infrastructure.Data;

public static class DataSeeder
{
    private static readonly string[] PersonNames =
    [
        "Maria Fernanda Torres",
        "Carlos Andres Mendoza",
        "Andrea Carolina Vera",
        "Jorge Luis Andrade",
        "Daniela Salazar",
        "Jose Miguel Cardenas",
        "Paola Cristina Zambrano",
        "Luis Alberto Hidalgo",
        "Sofia Valentina Mera",
        "Juan Sebastian Rivas",
        "Gabriela Alejandra Leon",
        "Roberto Xavier Molina",
        "Veronica Isabel Paredes",
        "Diego Fernando Castro",
        "Camila Estefania Aguilar",
        "Mateo Nicolas Guerrero",
        "Karla Michelle Segura",
        "Francisco Javier Arias",
        "Adriana Lucia Bravo",
        "Ricardo Antonio Delgado"
    ];

    private static readonly string[] Descriptions =
    [
        "Pago de servicio basico",
        "Compra en supermercado",
        "Transferencia recibida",
        "Retiro en cajero automatico",
        "Deposito en ventanilla",
        "Pago de tarjeta de credito",
        "Compra en comercio afiliado",
        "Pago de suscripcion digital",
        "Transferencia a tercero",
        "Reversa de transaccion"
    ];

    private static readonly string[] Categories =
    [
        "Servicios",
        "Alimentos",
        "Transferencias",
        "Retiros",
        "Depositos",
        "Tarjetas",
        "Compras",
        "Entretenimiento",
        "Educacion",
        "Salud"
    ];

    public static async Task SeedAsync(AppDbContext context, int totalMovements = 1500, CancellationToken cancellationToken = default)
    {
        if (await context.Movements.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var random = new Random(20250615);
        var accountIds = Enumerable.Range(1, 25).Select(_ => Guid.NewGuid()).ToArray();

        var movements = Enumerable.Range(1, totalMovements)
            .Select(index => CreateMovement(index, accountIds, now, random))
            .ToArray();

        await context.Movements.AddRangeAsync(movements, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static Movement CreateMovement(int index, Guid[] accountIds, DateTime now, Random random)
    {
        var type = Pick(random, Enum.GetValues<MovementType>());
        var status = Pick(random, Enum.GetValues<MovementStatus>());
        var channel = Pick(random, Enum.GetValues<MovementChannel>());
        var minutesBack = random.Next(0, (int)TimeSpan.FromDays(90).TotalMinutes);
        var transactionDate = now.AddMinutes(-minutesBack);
        var createdAt = transactionDate.AddMinutes(random.Next(0, 180));

        if (createdAt > now)
        {
            createdAt = transactionDate;
        }

        var rawAmount = Math.Round((decimal)(random.NextDouble() * 2499 + 1), 2);
        var sign = type switch
        {
            MovementType.Credit => 1,
            MovementType.Debit => -1,
            _ => random.Next(0, 2) == 0 ? -1 : 1
        };

        return new Movement
        {
            Id = Guid.NewGuid(),
            AccountId = Pick(random, accountIds),
            Type = type,
            PersonName = Pick(random, PersonNames),
            Description = Pick(random, Descriptions),
            Reference = $"BG-{now:yyyyMMdd}-{index:000000}-{random.Next(100, 999)}",
            Amount = rawAmount * sign,
            Currency = "USD",
            Status = status,
            TransactionDate = transactionDate,
            CreatedAt = createdAt,
            Category = Pick(random, Categories),
            Channel = channel
        };
    }

    private static T Pick<T>(Random random, IReadOnlyList<T> values)
    {
        return values[random.Next(values.Count)];
    }
}
