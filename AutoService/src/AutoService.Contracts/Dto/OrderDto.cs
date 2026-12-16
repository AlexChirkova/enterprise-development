using AutoService.Contracts.Interfaces;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Заказ на обслуживание автомобиля
/// </summary>
public class OrderDto : IEntityDto
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Идентификатор автомобиля
    /// </summary>
    public required int CarId { get; init; }

    /// <summary>
    /// Государственный номер автомобиля
    /// </summary>
    public required string LicensePlate { get; init; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public required int ClientId { get; init; }

    /// <summary>
    /// ФИО клиента
    /// </summary>
    public required string ClientFullName { get; init; }

    /// <summary>
    /// Идентификатор механика
    /// </summary>
    public required int MechanicId { get; init; }

    /// <summary>
    /// ФИО механика
    /// </summary>
    public required string MechanicFullName { get; init; }

    /// <summary>
    /// Виды работ в заказе
    /// </summary>
    public required IReadOnlyList<WorkTypeDto> WorkTypes { get; init; }

    /// <summary>
    /// Дата и время приёма в UTC
    /// </summary>
    public required DateTime ReceivedAt { get; init; }

    /// <summary>
    /// Дата и время выдачи в UTC. Null, если автомобиль ещё в работе
    /// </summary>
    public DateTime? IssuedAt { get; init; }
}
