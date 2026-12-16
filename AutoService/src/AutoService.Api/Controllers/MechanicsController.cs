using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Механики автосервиса
/// </summary>
/// <param name="service">Сервис механиков</param>
/// <param name="logger">Логгер</param>
[Route("api/mechanics")]
public class MechanicsController(IMechanicService service, ILogger<MechanicsController> logger)
    : CrudControllerBase<MechanicDto, MechanicEditDto>(service, logger);
