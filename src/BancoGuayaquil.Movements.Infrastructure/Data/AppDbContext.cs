using BancoGuayaquil.Movements.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoGuayaquil.Movements.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var movement = modelBuilder.Entity<Movement>();

        movement.ToTable("Movements");
        movement.HasKey(item => item.Id);

        movement.Property(item => item.Id).ValueGeneratedNever();
        movement.Property(item => item.PersonName).HasMaxLength(120).IsRequired();
        movement.Property(item => item.Description).HasMaxLength(240).IsRequired();
        movement.Property(item => item.Reference).HasMaxLength(60).IsRequired();
        movement.Property(item => item.Amount).HasPrecision(18, 2);
        movement.Property(item => item.Currency).HasMaxLength(3).IsRequired();
        movement.Property(item => item.Category).HasMaxLength(80).IsRequired();

        movement.Property(item => item.Type).HasConversion<string>().HasMaxLength(20);
        movement.Property(item => item.Status).HasConversion<string>().HasMaxLength(20);
        movement.Property(item => item.Channel).HasConversion<string>().HasMaxLength(20);

        movement.HasIndex(item => item.Reference).IsUnique();
        movement.HasIndex(item => item.TransactionDate);
        movement.HasIndex(item => item.PersonName);
    }
}
