namespace AutoService.Domain.Exceptions;

/// <summary>
/// Исключение при удалении записи, на которую ссылаются другие записи
/// </summary>
/// <param name="message">Описание причины для пользователя</param>
public class EntityInUseException(string message) : Exception(message);
