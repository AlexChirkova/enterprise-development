using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Данные для создания и изменения заказа.
/// Клиентом заказа становится владелец автомобиля
/// </summary>
public class OrderEditDto : IValidatableObject
{
    /// <summary>
    /// Самая ранняя допустимая дата приёма
    /// </summary>
    private static readonly DateTimeOffset _minReceivedAt = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Идентификатор автомобиля
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Укажите автомобиль")]
    public int CarId { get; set; }

    /// <summary>
    /// Идентификатор механика
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Укажите механика")]
    public int MechanicId { get; set; }

    /// <summary>
    /// Идентификаторы видов работ
    /// </summary>
    [Required(ErrorMessage = "Укажите виды работ")]
    [MinLength(1, ErrorMessage = "В заказе должен быть хотя бы один вид работ")]
    [MaxLength(20, ErrorMessage = "В заказе не может быть больше 20 видов работ")]
    public List<int> WorkTypeIds { get; set; } = [];

    /// <summary>
    /// Дата и время приёма с часовым поясом, например 2026-12-10T10:00:00Z
    /// </summary>
    public DateTimeOffset ReceivedAt { get; set; }

    /// <summary>
    /// Дата и время выдачи с часовым поясом. Null, если автомобиль ещё в работе
    /// </summary>
    public DateTimeOffset? IssuedAt { get; set; }

    /// <summary>
    /// Проверяет даты заказа и список видов работ
    /// </summary>
    /// <param name="validationContext">Контекст проверки</param>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var latestAllowed = DateTimeOffset.UtcNow.AddDays(1);

        if (ReceivedAt < _minReceivedAt || ReceivedAt > latestAllowed)
        {
            yield return new ValidationResult(
                "Дата приёма должна быть не раньше 2000 года и не позже завтрашнего дня", [nameof(ReceivedAt)]);
        }

        if (IssuedAt < ReceivedAt)
        {
            yield return new ValidationResult("Дата выдачи не может быть раньше даты приёма", [nameof(IssuedAt)]);
        }

        if (IssuedAt > latestAllowed)
        {
            yield return new ValidationResult("Дата выдачи не может быть позже завтрашнего дня", [nameof(IssuedAt)]);
        }

        // При null в запросе ошибку уже выдал атрибут Required
        if (WorkTypeIds is null)
        {
            yield break;
        }

        if (WorkTypeIds.Any(id => id <= 0))
        {
            yield return new ValidationResult(
                "Идентификаторы видов работ должны быть положительными", [nameof(WorkTypeIds)]);
        }

        if (WorkTypeIds.Distinct().Count() != WorkTypeIds.Count)
        {
            yield return new ValidationResult("Виды работ в заказе не должны повторяться", [nameof(WorkTypeIds)]);
        }
    }
}
