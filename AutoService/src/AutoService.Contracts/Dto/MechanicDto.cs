using AutoService.Contracts.Enums;
using AutoService.Contracts.Interfaces;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Механик автосервиса
/// </summary>
public class MechanicDto : IEntityDto
{
    /// <summary>
    /// Идентификатор механика
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// Номер паспорта
    /// </summary>
    public required string PassportNumber { get; init; }

    /// <summary>
    /// ФИО механика
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Специализация
    /// </summary>
    public required SpecializationDto Specialization { get; init; }

    /// <summary>
    /// Стаж работы в годах
    /// </summary>
    public required int ExperienceYears { get; init; }
}
