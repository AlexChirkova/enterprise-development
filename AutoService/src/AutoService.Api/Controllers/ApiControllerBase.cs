using System.Runtime.CompilerServices;
using AutoService.Contracts.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Базовый контроллер API. Выполняет действие, записывает ошибки в лог
/// и превращает исключения в ответы с нужным кодом
/// </summary>
/// <param name="logger">Логгер контроллера</param>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase(ILogger logger) : ControllerBase
{
    /// <summary>
    /// Логгер контроллера
    /// </summary>
    protected ILogger Logger => logger;

    /// <summary>
    /// Выполняет действие, которое возвращает данные
    /// </summary>
    /// <typeparam name="T">Тип данных ответа</typeparam>
    /// <param name="action">Действие контроллера</param>
    /// <param name="operation">Название действия для лога</param>
    protected async Task<ActionResult<T>> ExecuteAsync<T>(Func<Task<ActionResult<T>>> action,
        [CallerMemberName] string operation = "")
    {
        try
        {
            return await action();
        }
        catch (Exception exception)
        {
            return HandleException(exception, operation);
        }
    }

    /// <summary>
    /// Выполняет действие, которое не возвращает данных
    /// </summary>
    /// <param name="action">Действие контроллера</param>
    /// <param name="operation">Название действия для лога</param>
    protected async Task<ActionResult> ExecuteAsync(Func<Task<ActionResult>> action,
        [CallerMemberName] string operation = "")
    {
        try
        {
            return await action();
        }
        catch (Exception exception)
        {
            return HandleException(exception, operation);
        }
    }

    /// <summary>
    /// Записывает исключение в лог и формирует ответ.
    /// Текст внутренних ошибок пользователю не показывается
    /// </summary>
    /// <param name="exception">Исключение</param>
    /// <param name="operation">Название действия</param>
    private ObjectResult HandleException(Exception exception, string operation)
    {
        switch (exception)
        {
            case BusinessRuleException:
                logger.LogWarning("{Operation}: данные отклонены. {Reason}", operation, exception.Message);
                return Problem(
                    title: "Данные нарушают правила автосервиса",
                    detail: exception.Message,
                    statusCode: StatusCodes.Status400BadRequest);

            case ConflictException:
                logger.LogWarning("{Operation}: операция отклонена. {Reason}", operation, exception.Message);
                return Problem(
                    title: "Операция противоречит сохранённым данным",
                    detail: exception.Message,
                    statusCode: StatusCodes.Status409Conflict);

            default:
                logger.LogError(exception, "{Operation}: ошибка при обработке запроса", operation);
                return Problem(
                    title: "Внутренняя ошибка сервера",
                    detail: "Не удалось выполнить запрос. Попробуйте позже",
                    statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
