using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Данные для создания и изменения автомобиля
/// </summary>
public class CarEditDto : IValidatableObject
{
    /// <summary>
    /// Государственный номер, например А123ВС163. Буквы кириллицей
    /// </summary>
    [Required(ErrorMessage = "Укажите государственный номер")]
    [RegularExpression(@"^[АВЕКМНОРСТУХ]\d{3}[АВЕКМНОРСТУХ]{2}\d{2,3}$",
        ErrorMessage = "Номер должен быть в формате А123ВС163: заглавные буквы кириллицей, цифры, код региона")]
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// Марка
    /// </summary>
    [Required(ErrorMessage = "Укажите марку автомобиля")]
    [StringLength(50, ErrorMessage = "Марка не должна быть длиннее 50 символов")]
    [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Марка не должна начинаться или заканчиваться пробелом")]
    public string Brand { get; set; } = string.Empty;

    /// <summary>
    /// Модель
    /// </summary>
    [Required(ErrorMessage = "Укажите модель автомобиля")]
    [StringLength(50, ErrorMessage = "Модель не должна быть длиннее 50 символов")]
    [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Модель не должна начинаться или заканчиваться пробелом")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Год выпуска
    /// </summary>
    [Range(1950, 2100, ErrorMessage = "Год выпуска должен быть не раньше 1950")]
    public int Year { get; set; }

    /// <summary>
    /// Идентификатор владельца
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Укажите владельца автомобиля")]
    public int OwnerId { get; set; }

    /// <summary>
    /// Проверяет, что год выпуска не больше следующего года
    /// </summary>
    /// <param name="validationContext">Контекст проверки</param>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var maxYear = DateTime.UtcNow.Year + 1;
        if (Year > maxYear)
        {
            yield return new ValidationResult($"Год выпуска не может быть больше {maxYear}", [nameof(Year)]);
        }
    }
}
