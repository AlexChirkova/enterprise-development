using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Domain.Exceptions;
using AutoService.Domain.Interfaces;

namespace AutoService.Application.Services;

/// <summary>
/// Общая реализация операций CRUD поверх хранилища.
/// Наследник задаёт хранилище, преобразование в DTO и сборку сущности из входных данных
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
/// <typeparam name="TDto">DTO для чтения</typeparam>
/// <typeparam name="TEditDto">DTO для создания и изменения</typeparam>
public abstract class CrudServiceBase<TEntity, TDto, TEditDto> : ICrudService<TDto, TEditDto>
    where TEntity : class, IEntity
    where TDto : class, IEntityDto
    where TEditDto : class
{
    /// <summary>
    /// Хранилище сущностей
    /// </summary>
    protected abstract IRepository<TEntity> Repository { get; }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await Repository.GetAllAsync(cancellationToken);
        return [.. entities.Select(MapToDto)];
    }

    /// <inheritdoc />
    public async Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<TDto> CreateAsync(TEditDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await BuildEntityAsync(null, dto, cancellationToken);
        var created = await Repository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<TDto?> UpdateAsync(int id, TEditDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await Repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        var entity = await BuildEntityAsync(existing, dto, cancellationToken);
        var updated = await Repository.UpdateAsync(entity, cancellationToken);
        return updated is null ? null : MapToDto(updated);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await Repository.DeleteAsync(id, cancellationToken);
        }
        catch (EntityInUseException exception)
        {
            throw new ConflictException(exception.Message);
        }
    }

    /// <summary>
    /// Преобразует сущность в DTO
    /// </summary>
    /// <param name="entity">Сущность со связанными данными</param>
    protected abstract TDto MapToDto(TEntity entity);

    /// <summary>
    /// Проверяет входные данные по правилам автосервиса и собирает из них сущность
    /// </summary>
    /// <param name="existing">Сохранённая сущность при изменении, null при создании</param>
    /// <param name="dto">Входные данные</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <exception cref="BusinessRuleException">Данные нарушают правила автосервиса</exception>
    /// <exception cref="ConflictException">Изменение противоречит сохранённым данным</exception>
    protected abstract Task<TEntity> BuildEntityAsync(TEntity? existing, TEditDto dto,
        CancellationToken cancellationToken);
}
