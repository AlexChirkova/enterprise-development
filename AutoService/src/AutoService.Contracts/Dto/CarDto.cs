using AutoService.Contracts.Interfaces;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Автомобиль клиента
/// </summary>
public class CarDto : IEntityDto
{
    /// <summary>
    /// Идентификатор автомобиля
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Государственный номер
    /// </summary>
    public required string LicensePlate { get; init; }

    /// <summary>
    /// Марка
    /// </summary>
    public required string Brand { get; init; }

    /// <summary>
    /// Модель
    /// </summary>
    public required string Model { get; init; }

    /// <summary>
    /// Год выпуска
    /// </summary>
    public required int Year { get; init; }

    /// <summary>
    /// Идентификатор владельца
    /// </summary>
    public required int OwnerId { get; init; }

    /// <summary>
    /// ФИО владельца
    /// </summary>
    public required string OwnerFullName { get; init; }
}
