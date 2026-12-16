using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис управления видами работ
/// </summary>
/// <param name="workTypes">Хранилище видов работ</param>
/// <param name="orders">Хранилище заказов</param>
public class WorkTypeService(IWorkTypeRepository workTypes, IOrderRepository orders)
    : CrudServiceBase<WorkType, WorkTypeDto, WorkTypeEditDto>, IWorkTypeService
{
    /// <inheritdoc />
    protected override IRepository<WorkType> Repository => workTypes;

    /// <inheritdoc />
    protected override WorkTypeDto MapToDto(WorkType entity)
    {
        return entity.ToDto();
    }

    /// <inheritdoc />
    protected override async Task<WorkType> BuildEntityAsync(WorkType? existing, WorkTypeEditDto dto,
        CancellationToken cancellationToken)
    {
        var category = dto.Category.ToDomain();

        // Смена категории нарушит соответствие работы механику в существующих заказах
        if (existing is not null
            && existing.Category != category
            && await orders.ExistsByWorkTypeAsync(existing.Id, cancellationToken))
        {
            throw new ConflictException("Нельзя сменить категорию вида работ, который уже есть в заказах");
        }

        return new WorkType
        {
            Id = existing?.Id ?? 0,
            Name = dto.Name,
            Category = category,
            Cost = dto.Cost,
            Duration = TimeSpan.FromMinutes(dto.DurationMinutes)
        };
    }
}
