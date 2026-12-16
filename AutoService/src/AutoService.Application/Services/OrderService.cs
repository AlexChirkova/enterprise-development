using AutoService.Application.Mapping;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Entities;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Сервис управления заказами
/// </summary>
/// <param name="orders">Хранилище заказов</param>
/// <param name="cars">Хранилище автомобилей</param>
/// <param name="mechanics">Хранилище механиков</param>
/// <param name="workTypes">Хранилище видов работ</param>
public class OrderService(
    IOrderRepository orders,
    ICarRepository cars,
    IMechanicRepository mechanics,
    IWorkTypeRepository workTypes)
    : CrudServiceBase<Order, OrderDto, OrderEditDto>, IOrderService
{
    /// <inheritdoc />
    protected override IRepository<Order> Repository => orders;

    /// <inheritdoc />
    protected override OrderDto MapToDto(Order entity)
    {
        return entity.ToDto();
    }

    /// <summary>
    /// Проверяет заказ и собирает его. Клиентом нового заказа становится владелец автомобиля,
    /// а все виды работ должны относиться к специализации механика
    /// </summary>
    /// <param name="existing">Сохранённый заказ при изменении, null при создании</param>
    /// <param name="dto">Данные заказа</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <exception cref="BusinessRuleException">Данные заказа нарушают правила автосервиса</exception>
    protected override async Task<Order> BuildEntityAsync(Order? existing, OrderEditDto dto,
        CancellationToken cancellationToken)
    {
        var car = await cars.GetByIdAsync(dto.CarId, cancellationToken)
            ?? throw new BusinessRuleException($"Автомобиль с идентификатором {dto.CarId} не найден");

        var mechanic = await mechanics.GetByIdAsync(dto.MechanicId, cancellationToken)
            ?? throw new BusinessRuleException($"Механик с идентификатором {dto.MechanicId} не найден");

        if (dto.WorkTypeIds.Count == 0)
        {
            throw new BusinessRuleException("В заказе должен быть хотя бы один вид работ");
        }

        var orderWorkTypes = await workTypes.GetByIdsAsync(dto.WorkTypeIds, cancellationToken);

        var missingIds = dto.WorkTypeIds.Except(orderWorkTypes.Select(workType => workType.Id)).ToList();
        if (missingIds.Count > 0)
        {
            throw new BusinessRuleException(
                $"Не найдены виды работ с идентификаторами: {string.Join(", ", missingIds)}");
        }

        var unsuitableNames = orderWorkTypes
            .Where(workType => workType.Category != mechanic.Specialization)
            .Select(workType => workType.Name)
            .ToList();
        if (unsuitableNames.Count > 0)
        {
            throw new BusinessRuleException($"Механик {mechanic.FullName} не выполняет работы "
                + $"другой специализации: {string.Join(", ", unsuitableNames)}");
        }

        // Клиент заказа — тот, кто сдал автомобиль. Если автомобиль в заказе не меняется,
        // клиент остаётся прежним, даже если у автомобиля с тех пор сменился владелец
        var clientId = existing is not null && existing.CarId == car.Id ? existing.ClientId : car.OwnerId;

        return new Order
        {
            Id = existing?.Id ?? 0,
            CarId = car.Id,
            ClientId = clientId,
            MechanicId = mechanic.Id,
            WorkTypes = [.. orderWorkTypes],
            ReceivedAt = dto.ReceivedAt.UtcDateTime,
            IssuedAt = dto.IssuedAt?.UtcDateTime
        };
    }
}
