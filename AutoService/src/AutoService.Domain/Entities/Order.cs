using AutoService.Domain.Interfaces;

namespace AutoService.Domain.Entities;

/// <summary>
/// Заказ на обслуживание автомобиля
/// </summary>
public class Order : IEntity
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор обслуживаемого автомобиля
    /// </summary>
    public int CarId { get; set; }

    /// <summary>
    /// Обслуживаемый автомобиль
    /// </summary>
    public Car Car { get; set; } = null!;

    /// <summary>
    /// Идентификатор клиента, сдавшего автомобиль
    /// </summary>
    public int ClientId { get; set; }

    /// <summary>
    /// Клиент, сдавший автомобиль
    /// </summary>
    public Client Client { get; set; } = null!;

    /// <summary>
    /// Идентификатор механика, выполняющего заказ
    /// </summary>
    public int MechanicId { get; set; }

    /// <summary>
    /// Механик, выполняющий заказ
    /// </summary>
    public Mechanic Mechanic { get; set; } = null!;

    /// <summary>
    /// Виды работ в заказе
    /// </summary>
    public List<WorkType> WorkTypes { get; set; } = [];

    /// <summary>
    /// Дата и время приёма автомобиля в UTC
    /// </summary>
    public required DateTime ReceivedAt { get; set; }

    /// <summary>
    /// Дата и время выдачи автомобиля в UTC. Null, если автомобиль ещё в работе
    /// </summary>
    public DateTime? IssuedAt { get; set; }
}
