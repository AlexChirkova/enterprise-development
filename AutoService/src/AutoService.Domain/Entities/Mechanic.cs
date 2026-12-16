using AutoService.Domain.Enums;
using AutoService.Domain.Interfaces;

namespace AutoService.Domain.Entities;

/// <summary>
/// Механик автосервиса
/// </summary>
public class Mechanic : IEntity
{
    /// <summary>
    /// Идентификатор механика
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер паспорта
    /// </summary>
    public required string PassportNumber { get; set; }

    /// <summary>
    /// ФИО механика
    /// </summary>
    public required string FullName { get; set; }

    /// <summary>
    /// Специализация механика
    /// </summary>
    public required Specialization Specialization { get; set; }

    /// <summary>
    /// Стаж работы в годах
    /// </summary>
    public required int ExperienceYears { get; set; }
}
