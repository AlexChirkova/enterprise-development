using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранилище видов работ в памяти
/// </summary>
/// <param name="store">Данные в памяти</param>
public class WorkTypeRepository(InMemoryStore store) : InMemoryRepository<WorkType>(store), IWorkTypeRepository
{
    /// <inheritdoc />
    protected override List<WorkType> Items => Store.WorkTypes;

    /// <inheritdoc />
    public Task<IReadOnlyList<WorkType>> GetByIdsAsync(IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default)
    {
        var workTypes = Query(items => items.Where(workType => ids.Contains(workType.Id)));
        return Task.FromResult(workTypes);
    }

    /// <inheritdoc />
    protected override string? FindUsage(int id)
    {
        return Store.Orders.Any(order => order.WorkTypes.Any(workType => workType.Id == id))
            ? "Нельзя удалить вид работ, который есть в заказах"
            : null;
    }
}
