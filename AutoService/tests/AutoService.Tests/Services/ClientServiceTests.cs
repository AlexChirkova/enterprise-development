using AutoService.Application.Services;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;

namespace AutoService.Tests.Services;

/// <summary>
/// Тесты удаления клиентов
/// </summary>
public class ClientServiceTests
{
    private readonly ClientService _service;

    /// <summary>
    /// Создаёт сервис с новой копией начальных данных
    /// </summary>
    public ClientServiceTests()
    {
        var store = new InMemoryStore(new AutoServiceData());
        _service = new ClientService(new ClientRepository(store));
    }

    /// <summary>
    /// Проверяет, что нельзя удалить клиента, за которым записаны автомобили
    /// </summary>
    [Fact]
    public async Task DeleteRejectsClientWithCars()
    {
        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.DeleteAsync(1, TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет, что нового клиента без автомобилей и заказов можно удалить
    /// </summary>
    [Fact]
    public async Task DeleteRemovesClientWithoutCarsAndOrders()
    {
        var dto = new ClientEditDto { FullName = "Соколов Павел Игоревич", Phone = "+79171112233" };
        var client = await _service.CreateAsync(dto, TestContext.Current.CancellationToken);

        var deleted = await _service.DeleteAsync(client.Id, TestContext.Current.CancellationToken);

        Assert.True(deleted);
        Assert.Null(await _service.GetByIdAsync(client.Id, TestContext.Current.CancellationToken));
    }
}
