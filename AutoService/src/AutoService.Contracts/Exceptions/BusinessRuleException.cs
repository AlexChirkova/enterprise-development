namespace AutoService.Contracts.Exceptions;

/// <summary>
/// Исключение, когда данные запроса нарушают правила автосервиса.
/// Например, заказ ссылается на несуществующий автомобиль
/// </summary>
/// <param name="message">Описание нарушения для пользователя</param>
public class BusinessRuleException(string message) : Exception(message);
