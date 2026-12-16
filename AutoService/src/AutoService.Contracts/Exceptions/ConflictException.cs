namespace AutoService.Contracts.Exceptions;

/// <summary>
/// Исключение, когда операция противоречит уже сохранённым данным.
/// Например, удаление клиента, у которого есть заказы
/// </summary>
/// <param name="message">Описание причины для пользователя</param>
public class ConflictException(string message) : Exception(message);
