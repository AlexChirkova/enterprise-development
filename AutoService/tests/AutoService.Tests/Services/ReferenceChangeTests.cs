using AutoService.Application.Services;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Enums;
using AutoService.Contracts.Exceptions;
using AutoService.Domain.Seeds;
using AutoService.Infrastructure.InMemory;
using AutoService.Infrastructure.InMemory.Repositories;

namespace AutoService.Tests.Services;

/// <summary>
/// Тесты изменения механиков и видов работ, на которые ссылаются заказы
/// </summary>
public class ReferenceChangeTests
{
    private readonly MechanicService _mechanics;

    private readonly WorkTypeService _workTypes;

    /// <summary>
    /// Создаёт сервисы с новой копией начальных данных
    /// </summary>
    public ReferenceChangeTests()
    {
        var store = new InMemoryStore(new AutoServiceData());
        var orders = new OrderRepository(store);
        _mechanics = new MechanicService(new MechanicRepository(store), orders);
        _workTypes = new WorkTypeService(new WorkTypeRepository(store), orders);
    }

    /// <summary>
    /// Проверяет, что нельзя сменить специализацию механика, у которого есть заказы
    /// </summary>
    [Fact]
    public async Task UpdateRejectsSpecializationChangeForMechanicWithOrders()
    {
        var dto = new MechanicEditDto
        {
            PassportNumber = "3612 458301",
            FullName = "Сергеев Олег Викторович",
            Specialization = SpecializationDto.Diagnostics,
            ExperienceYears = 14
        };

        await Assert.ThrowsAsync<ConflictException>(() =>
            _mechanics.UpdateAsync(1, dto, TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет, что у используемого вида работ можно поменять цену, но не категорию
    /// </summary>
    [Fact]
    public async Task UpdateAllowsCostChangeButRejectsCategoryChange()
    {
        var dto = new WorkTypeEditDto
        {
            Name = "Замена сайлентблоков",
            Category = SpecializationDto.Suspension,
            Cost = 4500m,
            DurationMinutes = 120
        };

        var updated = await _workTypes.UpdateAsync(6, dto, TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(4500m, updated.Cost);

        dto.Category = SpecializationDto.BodyWork;
        await Assert.ThrowsAsync<ConflictException>(() =>
            _workTypes.UpdateAsync(6, dto, TestContext.Current.CancellationToken));
    }
}
