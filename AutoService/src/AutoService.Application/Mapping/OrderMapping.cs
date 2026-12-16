using AutoService.Contracts.Dto;
using AutoService.Domain.Entities;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование заказа в DTO
/// </summary>
public static class OrderMapping
{
    /// <summary>
    /// Создаёт DTO заказа. Автомобиль, клиент, механик и виды работ должны быть загружены
    /// </summary>
    /// <param name="order">Заказ</param>
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CarId = order.CarId,
            LicensePlate = order.Car.LicensePlate,
            ClientId = order.ClientId,
            ClientFullName = order.Client.FullName,
            MechanicId = order.MechanicId,
            MechanicFullName = order.Mechanic.FullName,
            WorkTypes = [.. order.WorkTypes.OrderBy(workType => workType.Id).Select(workType => workType.ToDto())],
            ReceivedAt = order.ReceivedAt,
            IssuedAt = order.IssuedAt
        };
    }
}
