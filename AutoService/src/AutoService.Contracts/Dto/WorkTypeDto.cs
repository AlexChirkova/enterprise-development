using AutoService.Contracts.Enums;
using AutoService.Contracts.Interfaces;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Вид работ
/// </summary>
public class WorkTypeDto : IEntityDto
{
    /// <summary>
    /// Идентификатор вида работ
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Название работы
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Категория работы
    /// </summary>
    public required SpecializationDto Category { get; init; }

    /// <summary>
    /// Стоимость в рублях
    /// </summary>
    public required decimal Cost { get; init; }

    /// <summary>
    /// Продолжительность в минутах
    /// </summary>
    public required int DurationMinutes { get; init; }
}
