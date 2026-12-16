using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Клиенты автосервиса
/// </summary>
/// <param name="service">Сервис клиентов</param>
/// <param name="logger">Логгер</param>
[Route("api/clients")]
public class ClientsController(IClientService service, ILogger<ClientsController> logger)
    : CrudControllerBase<ClientDto, ClientEditDto>(service, logger);
