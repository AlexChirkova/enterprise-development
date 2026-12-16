using AutoService.Contracts.Dto;

namespace AutoService.Contracts.Interfaces;

/// <summary>
/// Сервис управления заказами
/// </summary>
public interface IOrderService : ICrudService<OrderDto, OrderEditDto>;
