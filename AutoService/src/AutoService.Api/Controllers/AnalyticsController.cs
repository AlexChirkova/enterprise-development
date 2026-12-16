using AutoService.Contracts.Dto;
using AutoService.Contracts.Dto.Analytics;
using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Аналитические запросы по данным автосервиса
/// </summary>
/// <param name="analytics">Сервис аналитики</param>
/// <param name="logger">Логгер</param>
[Route("api/analytics")]
public class AnalyticsController(IAnalyticsService analytics, ILogger<AnalyticsController> logger)
    : ApiControllerBase(logger)
{
    /// <summary>
    /// Механики, которые специализируются на выбранном виде работ
    /// </summary>
    /// <param name="workTypeId">Идентификатор вида работ</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Механики по возрастанию идентификатора</response>
    /// <response code="404">Вид работ не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("work-types/{workTypeId:int}/mechanics")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<IReadOnlyList<MechanicDto>>> GetMechanicsByWorkType(int workTypeId,
        CancellationToken cancellationToken)
    {
        return ExecuteAsync<IReadOnlyList<MechanicDto>>(async () =>
        {
            var mechanics = await analytics.GetMechanicsByWorkTypeAsync(workTypeId, cancellationToken);
            if (mechanics is null)
            {
                return NotFound();
            }

            return Ok(mechanics);
        });
    }

    /// <summary>
    /// Клиенты, чьи автомобили обслуживал механик, по алфавиту ФИО.
    /// Учитываются все заказы механика, включая незавершённые
    /// </summary>
    /// <param name="mechanicId">Идентификатор механика</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Клиенты механика</response>
    /// <response code="404">Механик не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("mechanics/{mechanicId:int}/clients")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<IReadOnlyList<ClientDto>>> GetClientsByMechanic(int mechanicId,
        CancellationToken cancellationToken)
    {
        return ExecuteAsync<IReadOnlyList<ClientDto>>(async () =>
        {
            var clients = await analytics.GetClientsByMechanicAsync(mechanicId, cancellationToken);
            if (clients is null)
            {
                return NotFound();
            }

            return Ok(clients);
        });
    }

    /// <summary>
    /// Повторные обращения клиентов за месяц до даты отчёта.
    /// Обращение повторное, если у клиента уже был более ранний заказ
    /// </summary>
    /// <param name="reportDate">Дата отчёта в UTC, не входит в период. По умолчанию текущий момент</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Повторные обращения по клиентам и их общее количество</response>
    /// <response code="400">Дата указана в неверном формате или раньше 2000 года</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("repeat-visits")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<RepeatVisitsReportDto>> GetRepeatVisits([FromQuery] DateTime? reportDate,
        CancellationToken cancellationToken)
    {
        return ExecuteAsync<RepeatVisitsReportDto>(async () =>
        {
            var report = await analytics.GetRepeatVisitsAsync(reportDate ?? DateTime.UtcNow, cancellationToken);
            return Ok(report);
        });
    }

    /// <summary>
    /// Суммарная стоимость работ заказа
    /// </summary>
    /// <param name="orderId">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Стоимость работ заказа</response>
    /// <response code="404">Заказ не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("orders/{orderId:int}/cost")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<OrderCostDto>> GetOrderCost(int orderId, CancellationToken cancellationToken)
    {
        return ExecuteAsync<OrderCostDto>(async () =>
        {
            var cost = await analytics.GetOrderCostAsync(orderId, cancellationToken);
            if (cost is null)
            {
                return NotFound();
            }

            return Ok(cost);
        });
    }

    /// <summary>
    /// Пять видов работ, которые чаще всего встречаются в заказах.
    /// Учитываются все заказы, включая незавершённые
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Виды работ от самого частого</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("work-types/top")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<IReadOnlyList<WorkTypeUsageDto>>> GetTopWorkTypes(CancellationToken cancellationToken)
    {
        return ExecuteAsync<IReadOnlyList<WorkTypeUsageDto>>(async () =>
            Ok(await analytics.GetTopWorkTypesAsync(cancellationToken)));
    }
}
