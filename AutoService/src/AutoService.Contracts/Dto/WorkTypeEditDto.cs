using System.ComponentModel.DataAnnotations;
using AutoService.Contracts.Enums;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Данные для создания и изменения вида работ
/// </summary>
public class WorkTypeEditDto : IValidatableObject
{
    /// <summary>
    /// Название работы
    /// </summary>
    [Required(ErrorMessage = "Укажите название работы")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Название должно содержать от 3 до 100 символов")]
    [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Название не должно начинаться или заканчиваться пробелом")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Категория работы
    /// </summary>
    [EnumDataType(typeof(SpecializationDto), ErrorMessage = "Указана несуществующая категория")]
    public SpecializationDto Category { get; set; }

    /// <summary>
    /// Стоимость в рублях
    /// </summary>
    [Range(typeof(decimal), "1", "1000000", ErrorMessage = "Стоимость должна быть от 1 до 1 000 000 рублей")]
    public decimal Cost { get; set; }

    /// <summary>
    /// Продолжительность в минутах, не больше суток
    /// </summary>
    [Range(5, 1440, ErrorMessage = "Продолжительность должна быть от 5 минут до суток")]
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Проверяет, что стоимость указана не точнее копеек
    /// </summary>
    /// <param name="validationContext">Контекст проверки</param>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(Cost, 2) != Cost)
        {
            yield return new ValidationResult("Стоимость указывается с точностью до копеек", [nameof(Cost)]);
        }
    }
}
