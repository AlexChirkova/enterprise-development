using AutoService.Domain.Entities;
using AutoService.Infrastructure.MsSqlServer.Data.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Infrastructure.MsSqlServer.Data.Configurations;

/// <summary>
/// Таблица заказов и таблица связи заказов с видами работ
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <summary>
    /// Имя таблицы связи заказов с видами работ
    /// </summary>
    private const string OrderWorkTypesTable = "OrderWorkTypes";

    /// <summary>
    /// Настраивает связи заказа, даты в UTC и начальные данные
    /// </summary>
    /// <param name="builder">Построитель сущности</param>
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(order => order.ReceivedAt).HasConversion<UtcDateTimeConverter>();
        builder.Property(order => order.IssuedAt).HasConversion<UtcDateTimeConverter>();

        // Удалять клиента, автомобиль или механика с заказами нельзя
        builder.HasOne(order => order.Car)
            .WithMany()
            .HasForeignKey(order => order.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Client)
            .WithMany()
            .HasForeignKey(order => order.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(order => order.Mechanic)
            .WithMany()
            .HasForeignKey(order => order.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Связь многие ко многим: строки связи удаляются вместе с заказом,
        // а вид работ, который есть в заказах, удалить нельзя
        builder.HasMany(order => order.WorkTypes)
            .WithMany()
            .UsingEntity(
                OrderWorkTypesTable,
                right => right.HasOne(typeof(WorkType))
                    .WithMany()
                    .HasForeignKey("WorkTypeId")
                    .OnDelete(DeleteBehavior.Restrict),
                left => left.HasOne(typeof(Order))
                    .WithMany()
                    .HasForeignKey("OrderId")
                    .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.HasKey("OrderId", "WorkTypeId");
                    join.HasData(SeedData.Instance.Orders.SelectMany(order => order.WorkTypes.Select(workType => new
                    {
                        OrderId = order.Id,
                        WorkTypeId = workType.Id
                    })));
                });

        // В начальных данных у заказа заполнены навигации, а для миграции нужны только внешние ключи
        builder.HasData(SeedData.Instance.Orders.Select(order => new
        {
            order.Id,
            order.CarId,
            order.ClientId,
            order.MechanicId,
            order.ReceivedAt,
            order.IssuedAt
        }));
    }
}
