using AutoService.Contracts.Enums;
using AutoService.Contracts.Exceptions;
using AutoService.Domain.Enums;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование специализаций между доменом и DTO
/// </summary>
public static class SpecializationMapping
{
    /// <summary>
    /// Преобразует специализацию домена в значение для DTO
    /// </summary>
    /// <param name="specialization">Специализация домена</param>
    public static SpecializationDto ToDto(this Specialization specialization)
    {
        return (SpecializationDto)specialization;
    }

    /// <summary>
    /// Преобразует значение из DTO в специализацию домена
    /// </summary>
    /// <param name="specialization">Специализация из DTO</param>
    /// <exception cref="BusinessRuleException">Такой специализации нет</exception>
    public static Specialization ToDomain(this SpecializationDto specialization)
    {
        var value = (Specialization)specialization;
        if (!Enum.IsDefined(value))
        {
            throw new BusinessRuleException($"Специализации со значением {(int)specialization} не существует");
        }

        return value;
    }
}
