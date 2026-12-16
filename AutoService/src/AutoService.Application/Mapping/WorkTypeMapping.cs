using AutoService.Contracts.Dto;
using AutoService.Domain.Entities;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование вида работ в DTO
/// </summary>
public static class WorkTypeMapping
{
    /// <summary>
    /// Создаёт DTO вида работ
    /// </summary>
    /// <param name="workType">Вид работ</param>
    public static WorkTypeDto ToDto(this WorkType workType)
    {
        return new WorkTypeDto
        {
            Id = workType.Id,
            Name = workType.Name,
            Category = workType.Category.ToDto(),
            Cost = workType.Cost,
            DurationMinutes = (int)workType.Duration.TotalMinutes
        };
    }
}
