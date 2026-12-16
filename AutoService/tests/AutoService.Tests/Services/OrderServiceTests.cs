using AutoService.Application.Services;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;

namespace AutoService.Tests.Services;

/// <summary>
/// Тесты правил, по которым создаются заказы
/// </summary>
public class OrderServiceTests
{
    private readonly OrderService _service;

    /// <summary>
    /// Создаёт сервис с новой копией начальных данных
    /// </summary>
    public OrderServiceTests()
    {
        var store = new InMemoryStore(new AutoServiceData());
        _service = new OrderService(
            new OrderRepository(store),
            new CarRepository(store),
            new MechanicRepository(store),
            new WorkTypeRepository(store));
    }

    /// <summary>
    /// Проверяет, что клиентом нового заказа становится владелец автомобиля
    /// </summary>
    [Fact]
    public async Task CreateAssignsCarOwnerAsClient()
    {
        var dto = CreateDto(carId: 11, mechanicId: 1, workTypeIds: [1, 2]);

        var order = await _service.CreateAsync(dto, TestContext.Current.CancellationToken);

        Assert.Equal(21, order.Id);
        Assert.Equal(1, order.ClientId);
        int[] expected = [1, 2];
        Assert.Equal(expected, order.WorkTypes.Select(workType => workType.Id));
    }

    /// <summary>
    /// Проверяет, что механику нельзя поручить работу другой специализации
    /// </summary>
    [Fact]
    public async Task CreateRejectsWorkTypeOfOtherSpecialization()
    {
        var dto = CreateDto(carId: 1, mechanicId: 1, workTypeIds: [1, 5]);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.CreateAsync(dto, TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет, что заказ нельзя оформить на несуществующий автомобиль
    /// </summary>
    [Fact]
    public async Task CreateRejectsUnknownCar()
    {
        var dto = CreateDto(carId: 100, mechanicId: 1, workTypeIds: [1]);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _service.CreateAsync(dto, TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет, что при изменении заказа заменяется список работ, а клиент остаётся прежним
    /// </summary>
    [Fact]
    public async Task UpdateReplacesWorkTypesAndKeepsClient()
    {
        var dto = CreateDto(carId: 6, mechanicId: 1, workTypeIds: [2]);

        var order = await _service.UpdateAsync(6, dto, TestContext.Current.CancellationToken);

        Assert.NotNull(order);
        Assert.Equal(6, order.ClientId);
        int[] expected = [2];
        Assert.Equal(expected, order.WorkTypes.Select(workType => workType.Id));
    }

    /// <summary>
    /// Проверяет, что изменение несуществующего заказа возвращает null
    /// </summary>
    [Fact]
    public async Task UpdateReturnsNullForUnknownOrder()
    {
        var dto = CreateDto(carId: 1, mechanicId: 1, workTypeIds: [1]);

        var order = await _service.UpdateAsync(999, dto, TestContext.Current.CancellationToken);

        Assert.Null(order);
    }

    /// <summary>
    /// Создаёт данные заказа с фиксированными датами
    /// </summary>
    private static OrderEditDto CreateDto(int carId, int mechanicId, List<int> workTypeIds)
    {
        return new OrderEditDto
        {
            CarId = carId,
            MechanicId = mechanicId,
            WorkTypeIds = workTypeIds,
            ReceivedAt = new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero),
            IssuedAt = null
        };
    }
}
