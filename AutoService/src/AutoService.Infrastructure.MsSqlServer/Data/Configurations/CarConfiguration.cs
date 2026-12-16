using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Infrastructure.MsSqlServer.Data.Configurations;

/// <summary>
/// Таблица автомобилей
/// </summary>
public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    /// <summary>
    /// Настраивает столбцы, связь с владельцем и начальные данные автомобилей
    /// </summary>
    /// <param name="builder">Построитель сущности</param>
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.Property(car => car.LicensePlate).HasMaxLength(12);
        builder.Property(car => car.Brand).HasMaxLength(50);
        builder.Property(car => car.Model).HasMaxLength(50);
        builder.HasIndex(car => car.LicensePlate).IsUnique();

        builder.HasOne(car => car.Owner)
            .WithMany()
            .HasForeignKey(car => car.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // В начальных данных у автомобиля заполнен владелец, а для миграции нужен только внешний ключ
        builder.HasData(SeedData.Instance.Cars.Select(car => new
        {
            car.Id,
            car.LicensePlate,
            car.Brand,
            car.Model,
            car.Year,
            car.OwnerId
        }));
    }
}
