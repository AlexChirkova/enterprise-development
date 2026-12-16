using AutoService.Application.Services;
using AutoService.Contracts.Exceptions;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;

namespace AutoService.Tests.Services;

/// <summary>
/// Тесты сервиса аналитики на начальных данных.
/// Ожидаемые значения совпадают с тестами запросов из первой лабораторной
/// </summary>
public class AnalyticsServiceTests
{
    private readonly AnalyticsService _service;

    /// <summary>
    /// Создаёт сервис с новой копией начальных данных
    /// </summary>
    public AnalyticsServiceTests()
    {
        var store = new InMemoryStore(new AutoServiceData());
        _service = new AnalyticsService(
            new OrderRepository(store),
            new MechanicRepository(store),
            new WorkTypeRepository(store));
    }

    /// <summary>
    /// Проверяет вывод механиков, специализирующихся на виде работ
    /// </summary>
    [Fact]
    public async Task GetMechanicsByWorkTypeReturnsMechanicsOfSameSpecialization()
    {
        var mechanics = await _service.GetMechanicsByWorkTypeAsync(6, TestContext.Current.CancellationToken);

        Assert.NotNull(mechanics);
        int[] expected = [3, 4];
        Assert.Equal(expected, mechanics.Select(mechanic => mechanic.Id));
    }

    /// <summary>
    /// Проверяет, что для несуществующего вида работ возвращается null
    /// </summary>
    [Fact]
    public async Task GetMechanicsByWorkTypeReturnsNullForUnknownWorkType()
    {
        var mechanics = await _service.GetMechanicsByWorkTypeAsync(999, TestContext.Current.CancellationToken);

        Assert.Null(mechanics);
    }

    /// <summary>
    /// Проверяет вывод клиентов механика по алфавиту ФИО
    /// </summary>
    [Fact]
    public async Task GetClientsByMechanicReturnsClientsOrderedByFullName()
    {
        var clients = await _service.GetClientsByMechanicAsync(3, TestContext.Current.CancellationToken);

        Assert.NotNull(clients);
        int[] expected = [8, 2, 1, 5];
        Assert.Equal(expected, clients.Select(client => client.Id));
    }

    /// <summary>
    /// Проверяет подсчёт повторных обращений за месяц до 1 декабря 2026 года
    /// </summary>
    [Fact]
    public async Task GetRepeatVisitsCountsVisitsForMonthBeforeReportDate()
    {
        var reportDate = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

        var report = await _service.GetRepeatVisitsAsync(reportDate, TestContext.Current.CancellationToken);

        Assert.Equal(new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), report.PeriodStart);
        Assert.Equal(8, report.TotalCount);
        (int, int)[] expected = [(8, 3), (1, 2), (2, 1), (3, 1), (6, 1)];
        Assert.Equal(expected,
            report.Clients.Select(visit => (visit.ClientId, visit.VisitCount)));
    }

    /// <summary>
    /// Проверяет, что слишком ранняя дата отчёта отклоняется
    /// </summary>
    [Fact]
    public async Task GetRepeatVisitsRejectsTooEarlyReportDate()
    {
        var reportDate = new DateTime(1, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.GetRepeatVisitsAsync(reportDate, TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет суммарную стоимость работ заказа
    /// </summary>
    [Fact]
    public async Task GetOrderCostSumsWorkTypeCosts()
    {
        var cost = await _service.GetOrderCostAsync(18, TestContext.Current.CancellationToken);

        Assert.NotNull(cost);
        Assert.Equal(2, cost.WorkTypeCount);
        Assert.Equal(14800m, cost.TotalCost);
    }

    /// <summary>
    /// Проверяет топ-5 самых частых видов работ
    /// </summary>
    [Fact]
    public async Task GetTopWorkTypesReturnsFiveMostFrequent()
    {
        var topWorkTypes = await _service.GetTopWorkTypesAsync(TestContext.Current.CancellationToken);

        (int, int)[] expected = [(11, 6), (1, 5), (10, 4), (7, 3), (6, 2)];
        Assert.Equal(expected,
            topWorkTypes.Select(usage => (usage.WorkTypeId, usage.OrderCount)));
    }
}
