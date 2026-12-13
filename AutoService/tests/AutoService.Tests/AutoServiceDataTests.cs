using AutoService.Domain.Seeds;

namespace AutoService.Tests;

/// <summary>
/// Тесты начальных данных автосервиса
/// </summary>
/// <param name="data">Начальные данные автосервиса</param>
public class AutoServiceDataTests(AutoServiceData data) : IClassFixture<AutoServiceData>
{
    /// <summary>
    /// Проверяет, что в данных не меньше 10 экземпляров каждого класса
    /// </summary>
    [Fact]
    public void DataContainsAtLeastTenItemsOfEachType()
    {
        Assert.True(data.Clients.Count >= 10);
        Assert.True(data.Cars.Count >= 10);
        Assert.True(data.Mechanics.Count >= 10);
        Assert.True(data.WorkTypes.Count >= 10);
        Assert.True(data.Orders.Count >= 10);
    }

    /// <summary>
    /// Проверяет, что идентификаторы внутри каждой коллекции не повторяются
    /// </summary>
    [Fact]
    public void IdentifiersAreUnique()
    {
        Assert.Equal(data.Clients.Count, data.Clients.DistinctBy(client => client.Id).Count());
        Assert.Equal(data.Cars.Count, data.Cars.DistinctBy(car => car.Id).Count());
        Assert.Equal(data.Mechanics.Count, data.Mechanics.DistinctBy(mechanic => mechanic.Id).Count());
        Assert.Equal(data.WorkTypes.Count, data.WorkTypes.DistinctBy(workType => workType.Id).Count());
        Assert.Equal(data.Orders.Count, data.Orders.DistinctBy(order => order.Id).Count());
    }

    /// <summary>
    /// Проверяет, что в каждом заказе работы соответствуют специализации механика,
    /// клиент заказа является владельцем автомобиля, а дата выдачи не раньше даты приёма
    /// </summary>
    [Fact]
    public void OrdersAreConsistent()
    {
        Assert.All(data.Orders, order =>
        {
            Assert.Same(order.Car.Owner, order.Client);
            Assert.NotEmpty(order.WorkTypes);
            Assert.True(order.IssuedAt is null || order.IssuedAt >= order.ReceivedAt);
            Assert.All(order.WorkTypes, workType => Assert.Equal(order.Mechanic.Specialization, workType.Category));
        });
    }
}
