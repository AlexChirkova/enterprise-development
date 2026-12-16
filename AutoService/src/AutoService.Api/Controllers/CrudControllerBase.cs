using AutoService.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.Api.Controllers;

/// <summary>
/// Базовый контроллер с операциями CRUD. Маршрут задаёт наследник
/// </summary>
/// <typeparam name="TDto">DTO для чтения</typeparam>
/// <typeparam name="TEditDto">DTO для создания и изменения</typeparam>
/// <param name="service">Сервис записей</param>
/// <param name="logger">Логгер контроллера</param>
public abstract class CrudControllerBase<TDto, TEditDto>(ICrudService<TDto, TEditDto> service, ILogger logger)
    : ApiControllerBase(logger)
    where TDto : class, IEntityDto
    where TEditDto : class
{
    /// <summary>
    /// Возвращает все записи
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Список записей</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<IReadOnlyList<TDto>>> GetAll(CancellationToken cancellationToken)
    {
        return ExecuteAsync<IReadOnlyList<TDto>>(async () => Ok(await service.GetAllAsync(cancellationToken)));
    }

    /// <summary>
    /// Возвращает запись по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Найденная запись</response>
    /// <response code="404">Запись не найдена</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<TDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return ExecuteAsync<TDto>(async () =>
        {
            var dto = await service.GetByIdAsync(id, cancellationToken);
            if (dto is null)
            {
                return NotFound();
            }

            return Ok(dto);
        });
    }

    /// <summary>
    /// Создаёт запись
    /// </summary>
    /// <param name="dto">Данные новой записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="201">Созданная запись</response>
    /// <response code="400">Данные не прошли проверку или нарушают правила автосервиса</response>
    /// <response code="415">Тело запроса не в формате JSON</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPost]
    [EndpointSummary("Создаёт запись")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<TDto>> Create([FromBody] TEditDto dto, CancellationToken cancellationToken)
    {
        return ExecuteAsync<TDto>(async () =>
        {
            var created = await service.CreateAsync(dto, cancellationToken);
            Logger.LogInformation("Создана запись {Id}", created.Id);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        });
    }

    /// <summary>
    /// Изменяет запись
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="dto">Новые данные записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Изменённая запись</response>
    /// <response code="400">Данные не прошли проверку или нарушают правила автосервиса</response>
    /// <response code="415">Тело запроса не в формате JSON</response>
    /// <response code="404">Запись не найдена</response>
    /// <response code="409">Изменение противоречит сохранённым данным</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPut("{id:int}")]
    [EndpointSummary("Изменяет запись")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult<TDto>> Update(int id, [FromBody] TEditDto dto, CancellationToken cancellationToken)
    {
        return ExecuteAsync<TDto>(async () =>
        {
            var updated = await service.UpdateAsync(id, dto, cancellationToken);
            if (updated is null)
            {
                return NotFound();
            }

            Logger.LogInformation("Изменена запись {Id}", id);

            return Ok(updated);
        });
    }

    /// <summary>
    /// Удаляет запись
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="204">Запись удалена</response>
    /// <response code="404">Запись не найдена</response>
    /// <response code="409">На запись ссылаются другие записи</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return ExecuteAsync(async () =>
        {
            if (!await service.DeleteAsync(id, cancellationToken))
            {
                return NotFound();
            }

            Logger.LogInformation("Удалена запись {Id}", id);

            return NoContent();
        });
    }
}
