using AutoService.Contracts.Dto;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Виды работ
/// </summary>
/// <param name="service">Сервис видов работ</param>
/// <param name="logger">Логгер</param>
[Route("api/work-types")]
public class WorkTypesController(IWorkTypeService service, ILogger<WorkTypesController> logger)
    : CrudControllerBase<WorkTypeDto, WorkTypeEditDto>(service, logger);
