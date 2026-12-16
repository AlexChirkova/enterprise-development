using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Автомобили клиентов
/// </summary>
/// <param name="service">Сервис автомобилей</param>
/// <param name="logger">Логгер</param>
[Route("api/cars")]
public class CarsController(ICarService service, ILogger<CarsController> logger)
    : CrudControllerBase<CarDto, CarEditDto>(service, logger);
