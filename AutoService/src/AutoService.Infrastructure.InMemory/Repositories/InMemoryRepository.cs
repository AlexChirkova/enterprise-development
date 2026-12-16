using AutoService.Domain.Exceptions;
using AutoService.Domain.Interfaces;

namespace AutoService.Infrastructure.InMemory.Repositories;

/// <summary>
/// Общая реализация хранилища над коллекцией в памяти.
/// Связи между сущностями хранятся по внешним ключам, навигации заполняются при чтении
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
/// <param name="store">Данные в памяти</param>
public abstract class InMemoryRepository<TEntity>(InMemoryStore store) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Данные в памяти
    /// </summary>
    protected InMemoryStore Store => store;

    /// <summary>
    /// Коллекция сущностей этого хранилища
    /// </summary>
    protected abstract List<TEntity> Items { get; }

    /// <inheritdoc />
    public Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Query(items => items));
    }

    /// <inheritdoc />
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (store.SyncRoot)
        {
            var entity = Items.Find(item => item.Id == id);
            if (entity is not null)
            {
                LoadReferences(entity);
            }

            return Task.FromResult(entity);
        }
    }

    /// <inheritdoc />
    public Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        lock (store.SyncRoot)
        {
            // Связи проверяются до изменения коллекции: если связанной записи уже нет, коллекция не портится
            LoadReferences(entity);
            entity.Id = Items.Count == 0 ? 1 : Items.Max(item => item.Id) + 1;
            Items.Add(entity);

            return Task.FromResult(entity);
        }
    }

    /// <inheritdoc />
    public Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        lock (store.SyncRoot)
        {
            var index = Items.FindIndex(item => item.Id == entity.Id);
            if (index < 0)
            {
                return Task.FromResult<TEntity?>(null);
            }

            LoadReferences(entity);
            Items[index] = entity;

            return Task.FromResult<TEntity?>(entity);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (store.SyncRoot)
        {
            var index = Items.FindIndex(item => item.Id == id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            var usage = FindUsage(id);
            if (usage is not null)
            {
                throw new EntityInUseException(usage);
            }

            Items.RemoveAt(index);

            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Выбирает сущности под блокировкой и заполняет у них навигации
    /// </summary>
    /// <param name="query">Отбор и сортировка сущностей</param>
    protected IReadOnlyList<TEntity> Query(Func<IEnumerable<TEntity>, IEnumerable<TEntity>> query)
    {
        lock (store.SyncRoot)
        {
            List<TEntity> result = [.. query(Items)];
            result.ForEach(LoadReferences);

            return result;
        }
    }

    /// <summary>
    /// Заполняет навигации сущности по её внешним ключам.
    /// Если связанной записи нет, выбрасывает исключение
    /// </summary>
    /// <param name="entity">Сущность</param>
    protected virtual void LoadReferences(TEntity entity)
    {
    }

    /// <summary>
    /// Проверяет, ссылаются ли на сущность другие записи. Вызывается под блокировкой
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <returns>Причина, по которой сущность нельзя удалить, или null</returns>
    protected virtual string? FindUsage(int id)
    {
        return null;
    }
}
