using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Infrastructure.MsSqlServer.Data.Configurations;

/// <summary>
/// Таблица механиков
/// </summary>
public class MechanicConfiguration : IEntityTypeConfiguration<Mechanic>
{
    /// <summary>
    /// Настраивает столбцы и начальные данные механиков
    /// </summary>
    /// <param name="builder">Построитель сущности</param>
    public void Configure(EntityTypeBuilder<Mechanic> builder)
    {
        builder.Property(mechanic => mechanic.PassportNumber).HasMaxLength(11);
        builder.Property(mechanic => mechanic.FullName).HasMaxLength(150);
        builder.HasIndex(mechanic => mechanic.PassportNumber).IsUnique();

        builder.HasData(SeedData.Instance.Mechanics);
    }
}
