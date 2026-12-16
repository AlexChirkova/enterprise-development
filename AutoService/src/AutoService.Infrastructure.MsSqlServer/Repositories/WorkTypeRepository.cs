using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Хранилище видов работ в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class WorkTypeRepository(AutoServiceDbContext context) : EfRepository<WorkType>(context), IWorkTypeRepository
{
    /// <inheritdoc />
    protected override string InUseMessage => "Нельзя удалить вид работ, который есть в заказах";

    /// <inheritdoc />
    protected override Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken)
    {
        return Context.Orders.AnyAsync(
            order => order.WorkTypes.Any(workType => workType.Id == id),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkType>> GetByIdsAsync(IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default)
    {
        return await Context.WorkTypes
            .Where(workType => ids.Contains(workType.Id))
            .ToListAsync(cancellationToken);
    }
}
