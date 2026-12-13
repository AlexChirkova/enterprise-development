namespace AutoService.Domain.Entities;

/// <summary>
/// Заказ на обслуживание автомобиля
/// </summary>
public class Order
{
    /// <summary>
    /// Идентификатор заказа
    /// </summary>
    public required int Id { get; set; }

    /// <summary>
    /// Обслуживаемый автомобиль
    /// </summary>
    public required Car Car { get; set; }

    /// <summary>
    /// Клиент, сдавший автомобиль
    /// </summary>
    public required Client Client { get; set; }

    /// <summary>
    /// Механик, выполняющий заказ
    /// </summary>
    public required Mechanic Mechanic { get; set; }

    /// <summary>
    /// Виды работ в заказе
    /// </summary>
    public required List<WorkType> WorkTypes { get; set; }

    /// <summary>
    /// Дата и время приёма автомобиля в UTC
    /// </summary>
    public required DateTime ReceivedAt { get; set; }

    /// <summary>
    /// Дата и время выдачи автомобиля в UTC. Null, если автомобиль ещё в работе
    /// </summary>
    public DateTime? IssuedAt { get; set; }
}
