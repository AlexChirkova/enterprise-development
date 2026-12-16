using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Заказы на обслуживание автомобилей
/// </summary>
/// <param name="service">Сервис заказов</param>
/// <param name="logger">Логгер</param>
[Route("api/orders")]
public class OrdersController(IOrderService service, ILogger<OrdersController> logger)
    : CrudControllerBase<OrderDto, OrderEditDto>(service, logger);
