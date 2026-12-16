using AutoService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Infrastructure.MsSqlServer.Data.Configurations;

/// <summary>
/// Таблица видов работ
/// </summary>
public class WorkTypeConfiguration : IEntityTypeConfiguration<WorkType>
{
    /// <summary>
    /// Настраивает столбцы и начальные данные видов работ
    /// </summary>
    /// <param name="builder">Построитель сущности</param>
    public void Configure(EntityTypeBuilder<WorkType> builder)
    {
        builder.Property(workType => workType.Name).HasMaxLength(100);
        builder.Property(workType => workType.Cost).HasPrecision(18, 2);

        // Тип time не вмещает целые сутки, поэтому продолжительность хранится в минутах
        builder.Property(workType => workType.Duration)
            .HasColumnName("DurationMinutes")
            .HasConversion(duration => (int)duration.TotalMinutes, minutes => TimeSpan.FromMinutes(minutes));

        builder.HasData(SeedData.Instance.WorkTypes);
    }
}
