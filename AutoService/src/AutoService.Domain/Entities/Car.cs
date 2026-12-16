using AutoService.Domain.Interfaces;

namespace AutoService.Domain.Entities;

/// <summary>
/// Автомобиль клиента
/// </summary>
public class Car : IEntity
{
    /// <summary>
    /// Идентификатор автомобиля
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Государственный номер
    /// </summary>
    public required string LicensePlate { get; set; }

    /// <summary>
    /// Марка автомобиля
    /// </summary>
    public required string Brand { get; set; }

    /// <summary>
    /// Модель автомобиля
    /// </summary>
    public required string Model { get; set; }

    /// <summary>
    /// Год выпуска
    /// </summary>
    public required int Year { get; set; }

    /// <summary>
    /// Идентификатор владельца автомобиля
    /// </summary>
    public int OwnerId { get; set; }

    /// <summary>
    /// Владелец автомобиля
    /// </summary>
    public Client Owner { get; set; } = null!;
}
