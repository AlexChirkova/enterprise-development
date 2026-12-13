using AutoService.Domain.Seeds;

namespace AutoService.Tests;

/// <summary>
/// Тесты аналитических запросов автосервиса
/// </summary>
/// <param name="data">Начальные данные автосервиса</param>
public class QueryTests(AutoServiceData data) : IClassFixture<AutoServiceData>
{
    /// <summary>
    /// Дата, на которую строится отчёт. От неё отсчитывается последний месяц
    /// </summary>
    private static readonly DateTime _reportDate = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// Проверяет вывод механиков, специализирующихся на выбранном виде работ
    /// </summary>
    [Fact]
    public void GetMechanicsByWorkType()
    {
        const int workTypeId = 6;
        var selectedWorkType = data.WorkTypes.Single(workType => workType.Id == workTypeId);

        var mechanics = data.Mechanics
            .Where(mechanic => mechanic.Specialization == selectedWorkType.Category)
            .OrderBy(mechanic => mechanic.Id);

        int[] expected = [3, 4];
        Assert.Equal(expected, mechanics.Select(mechanic => mechanic.Id));
    }

    /// <summary>
    /// Проверяет вывод клиентов, чьи автомобили обслуживал указанный механик, упорядоченных по ФИО.
    /// Учитываются все заказы механика, включая незавершённые
    /// </summary>
    [Fact]
    public void GetClientsByMechanicOrderedByFullName()
    {
        const int mechanicId = 3;

        var clients = data.Orders
            .Where(order => order.Mechanic.Id == mechanicId)
            .Select(order => order.Client)
            .DistinctBy(client => client.Id)
            .OrderBy(client => client.FullName)
            .ThenBy(client => client.Id);

        int[] expected = [8, 2, 1, 5];
        Assert.Equal(expected, clients.Select(client => client.Id));
    }

    /// <summary>
    /// Проверяет количество повторных обращений клиентов за последний месяц.
    /// Обращение повторное, если у клиента уже был более ранний заказ.
    /// Начало месяца входит в период, дата отчёта не входит.
    /// Результат сгруппирован по клиентам, отдельно проверяется общее количество
    /// </summary>
    [Fact]
    public void CountRepeatVisitsForLastMonth()
    {
        var periodStart = _reportDate.AddMonths(-1);

        var repeatVisits = data.Orders
            .Where(order => order.ReceivedAt >= periodStart && order.ReceivedAt < _reportDate)
            .Where(order => data.Orders.Any(previous =>
                previous.Client.Id == order.Client.Id && previous.ReceivedAt < order.ReceivedAt))
            .GroupBy(order => order.Client.Id)
            .Select(group => (ClientId: group.Key, Count: group.Count()))
            .OrderByDescending(visit => visit.Count)
            .ThenBy(visit => visit.ClientId);

        (int ClientId, int Count)[] expected = [(8, 3), (1, 2), (2, 1), (3, 1), (6, 1)];
        Assert.Equal(expected, repeatVisits);
        Assert.Equal(8, repeatVisits.Sum(visit => visit.Count));
    }

    /// <summary>
    /// Проверяет суммарную стоимость работ выбранного заказа
    /// </summary>
    [Fact]
    public void GetOrderTotalCost()
    {
        const int orderId = 18;
        var selectedOrder = data.Orders.Single(order => order.Id == orderId);

        var totalCost = selectedOrder.WorkTypes.Sum(workType => workType.Cost);

        Assert.Equal(14800m, totalCost);
    }

    /// <summary>
    /// Проверяет топ 5 наиболее частых видов работ.
    /// Учитываются все заказы, включая незавершённые
    /// </summary>
    [Fact]
    public void GetTopFiveWorkTypes()
    {
        var topWorkTypes = data.Orders
            .SelectMany(order => order.WorkTypes)
            .GroupBy(workType => workType.Id)
            .Select(group => (WorkTypeId: group.Key, Count: group.Count()))
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.WorkTypeId)
            .Take(5);

        (int WorkTypeId, int Count)[] expected = [(11, 6), (1, 5), (10, 4), (7, 3), (6, 2)];
        Assert.Equal(expected, topWorkTypes);
    }
}
