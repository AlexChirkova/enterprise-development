using AutoService.Data.Entities;
using AutoService.Data.Queries;
using Xunit;

namespace AutoService.Tests;

public class QueriesTests
{
    [Fact]
    public async Task Mechanics_ByWorkType_ReturnsMechanicsOfCategory()
    {
        using var db = TestData.CreateContext();
        var q = new OrderQueries(db);

        var result = await q.GetMechanicsByWorkTypeAsync(workTypeId: 1);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, m => m.FullName == "Иванов Иван");
        Assert.Contains(result, m => m.FullName == "Петров Пётр");
    }

    [Fact]
    public async Task Clients_ByMechanic_ReturnsDistinctSorted()
    {
        using var db = TestData.CreateContext();
        var q = new OrderQueries(db);

        var result = await q.GetClientsServedByMechanicAsync(mechanicId: 1);

        Assert.Single(result);
        Assert.Equal("Алексеев Алексей", result[0].FullName);
    }

    [Fact]
    public async Task RepeatVisits_LastMonth_CountsClientsWithMoreThanOneOrder()
    {
        using var db = TestData.CreateContext();
        var q = new OrderQueries(db);

        var result = await q.GetRepeatVisitsLastMonthAsync();

        Assert.Equal(1, result);
    }

    [Fact]
    public async Task Order_TotalCost_ReturnsSumOfWorks()
    {
        using var db = TestData.CreateContext();
        var q = new OrderQueries(db);

        var result = await q.GetOrderTotalCostAsync(orderId: 2);

        Assert.Equal(4500m, result);
    }

    [Fact]
    public async Task TopWorkTypes_ReturnsOrderedByFrequency()
    {
        using var db = TestData.CreateContext();
        var q = new OrderQueries(db);

        var result = await q.GetTopWorkTypesAsync(5);

        Assert.Equal(3, result.Count);

        Assert.Equal("Замена масла", result[0].Name);
        Assert.Equal(3, result[0].Count);
    }
}
