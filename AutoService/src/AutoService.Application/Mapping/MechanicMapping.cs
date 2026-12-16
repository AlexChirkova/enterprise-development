using AutoService.Contracts.Dto;
using AutoService.Domain.Entities;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование механика в DTO
/// </summary>
public static class MechanicMapping
{
    /// <summary>
    /// Создаёт DTO механика
    /// </summary>
    /// <param name="mechanic">Механик</param>
    public static MechanicDto ToDto(this Mechanic mechanic)
    {
        return new MechanicDto
        {
            Id = mechanic.Id,
            PassportNumber = mechanic.PassportNumber,
            FullName = mechanic.FullName,
            Specialization = mechanic.Specialization.ToDto(),
            ExperienceYears = mechanic.ExperienceYears
        };
    }
}
