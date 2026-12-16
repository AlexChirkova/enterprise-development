using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Infrastructure.MsSqlServer.Data.Configurations;

/// <summary>
/// Таблица клиентов
/// </summary>
public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    /// <summary>
    /// Настраивает столбцы и начальные данные клиентов
    /// </summary>
    /// <param name="builder">Построитель сущности</param>
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.Property(client => client.FullName).HasMaxLength(150);
        builder.Property(client => client.Phone).HasMaxLength(12);

        builder.HasData(SeedData.Instance.Clients);
    }
}
