using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;
using AutoService.Infrastructure.MsSqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.MsSqlServer.Repositories;

/// <summary>
/// Хранилище заказов в базе данных
/// </summary>
/// <param name="context">Контекст базы данных</param>
public class OrderRepository(AutoServiceDbContext context) : EfRepository<Order>(context), IOrderRepository
{
    /// <inheritdoc />
    protected override IQueryable<Order> Query => Context.Orders
        .Include(order => order.Car)
        .Include(order => order.Client)
        .Include(order => order.Mechanic)
        .Include(order => order.WorkTypes)
        .AsSplitQuery();

    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> GetByMechanicAsync(int mechanicId,
        CancellationToken cancellationToken = default)
    {
        return await Query
            .Where(order => order.MechanicId == mechanicId)
            .OrderBy(order => order.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> GetReceivedBeforeAsync(DateTime before,
        CancellationToken cancellationToken = default)
    {
        return await Query
            .Where(order => order.ReceivedAt < before)
            .OrderBy(order => order.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByMechanicAsync(int mechanicId, CancellationToken cancellationToken = default)
    {
        return Context.Orders.AnyAsync(order => order.MechanicId == mechanicId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByWorkTypeAsync(int workTypeId, CancellationToken cancellationToken = default)
    {
        return Context.Orders.AnyAsync(
            order => order.WorkTypes.Any(workType => workType.Id == workTypeId),
            cancellationToken);
    }

    /// <summary>
    /// Приводит список работ заказа к новому: лишние связи удаляются, недостающие добавляются
    /// </summary>
    /// <param name="existing">Заказ из базы</param>
    /// <param name="source">Заказ с новым списком работ</param>
    protected override void UpdateRelations(Order existing, Order source)
    {
        var newIds = source.WorkTypes.Select(workType => workType.Id).ToHashSet();
        existing.WorkTypes.RemoveAll(workType => !newIds.Contains(workType.Id));

        var currentIds = existing.WorkTypes.Select(workType => workType.Id).ToHashSet();
        existing.WorkTypes.AddRange(source.WorkTypes.Where(workType => !currentIds.Contains(workType.Id)));
    }
}
