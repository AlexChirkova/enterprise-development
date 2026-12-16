using AutoService.Application.Common;
using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Dto.Analytics;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Аналитические запросы по данным автосервиса
/// </summary>
/// <param name="orders">Хранилище заказов</param>
/// <param name="mechanics">Хранилище механиков</param>
/// <param name="workTypes">Хранилище видов работ</param>
public class AnalyticsService(
    IOrderRepository orders,
    IMechanicRepository mechanics,
    IWorkTypeRepository workTypes) : IAnalyticsService
{
    private const int TopWorkTypesCount = 5;

    /// <summary>
    /// Самая ранняя дата отчёта о повторных обращениях
    /// </summary>
    private static readonly DateTime _minReportDate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public async Task<IReadOnlyList<MechanicDto>?> GetMechanicsByWorkTypeAsync(int workTypeId,
        CancellationToken cancellationToken = default)
    {
        var workType = await workTypes.GetByIdAsync(workTypeId, cancellationToken);
        if (workType is null)
        {
            return null;
        }

        var suitableMechanics = await mechanics.GetBySpecializationAsync(workType.Category, cancellationToken);

        return [.. suitableMechanics.OrderBy(mechanic => mechanic.Id).Select(mechanic => mechanic.ToDto())];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ClientDto>?> GetClientsByMechanicAsync(int mechanicId,
        CancellationToken cancellationToken = default)
    {
        if (await mechanics.GetByIdAsync(mechanicId, cancellationToken) is null)
        {
            return null;
        }

        var mechanicOrders = await orders.GetByMechanicAsync(mechanicId, cancellationToken);

        return
        [
            .. mechanicOrders
                .Select(order => order.Client)
                .DistinctBy(client => client.Id)
                .OrderBy(client => client.FullName)
                .ThenBy(client => client.Id)
                .Select(client => client.ToDto())
        ];
    }

    /// <inheritdoc />
    public async Task<RepeatVisitsReportDto> GetRepeatVisitsAsync(DateTime reportDate,
        CancellationToken cancellationToken = default)
    {
        var periodEnd = UtcDateTime.From(reportDate);
        if (periodEnd < _minReportDate)
        {
            throw new BusinessRuleException("Дата отчёта должна быть не раньше 2000 года");
        }

        var periodStart = periodEnd.AddMonths(-1);

        // Для проверки повторности нужны и заказы до начала периода
        var history = await orders.GetReceivedBeforeAsync(periodEnd, cancellationToken);
        var firstVisits = history
            .GroupBy(order => order.ClientId)
            .ToDictionary(group => group.Key, group => group.Min(order => order.ReceivedAt));

        var visits = history
            .Where(order => order.ReceivedAt >= periodStart && order.ReceivedAt > firstVisits[order.ClientId])
            .GroupBy(order => order.ClientId)
            .Select(group => new RepeatVisitDto
            {
                ClientId = group.Key,
                ClientFullName = group.First().Client.FullName,
                VisitCount = group.Count()
            })
            .OrderByDescending(visit => visit.VisitCount)
            .ThenBy(visit => visit.ClientId)
            .ToList();

        return new RepeatVisitsReportDto
        {
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            TotalCount = visits.Sum(visit => visit.VisitCount),
            Clients = visits
        };
    }

    /// <inheritdoc />
    public async Task<OrderCostDto?> GetOrderCostAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return null;
        }

        return new OrderCostDto
        {
            OrderId = order.Id,
            WorkTypeCount = order.WorkTypes.Count,
            TotalCost = order.WorkTypes.Sum(workType => workType.Cost)
        };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkTypeUsageDto>> GetTopWorkTypesAsync(
        CancellationToken cancellationToken = default)
    {
        var allOrders = await orders.GetAllAsync(cancellationToken);

        return
        [
            .. allOrders
                .SelectMany(order => order.WorkTypes)
                .GroupBy(workType => workType.Id)
                .Select(group => new WorkTypeUsageDto
                {
                    WorkTypeId = group.Key,
                    Name = group.First().Name,
                    OrderCount = group.Count()
                })
                .OrderByDescending(usage => usage.OrderCount)
                .ThenBy(usage => usage.WorkTypeId)
                .Take(TopWorkTypesCount)
        ];
    }
}
