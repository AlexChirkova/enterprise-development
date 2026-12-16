using AutoService.Domain.Enums;
using AutoService.Domain.Interfaces;

namespace AutoService.Domain.Entities;

/// <summary>
/// Вид работ, который выполняет автосервис
/// </summary>
public class WorkType : IEntity
{
    /// <summary>
    /// Идентификатор вида работ
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название работы
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Категория работы. Работу выполняет механик с такой же специализацией
    /// </summary>
    public required Specialization Category { get; set; }

    /// <summary>
    /// Стоимость работы в рублях
    /// </summary>
    public required decimal Cost { get; set; }

    /// <summary>
    /// Продолжительность работы
    /// </summary>
    public required TimeSpan Duration { get; set; }
}
