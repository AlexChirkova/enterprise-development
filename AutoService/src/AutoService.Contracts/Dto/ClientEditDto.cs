using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Данные для создания и изменения клиента
/// </summary>
public class ClientEditDto
{
    /// <summary>
    /// ФИО клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите ФИО клиента")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО должно содержать от 3 до 150 символов")]
    [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "ФИО не должно начинаться или заканчиваться пробелом")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона в формате +7XXXXXXXXXX
    /// </summary>
    [Required(ErrorMessage = "Укажите номер телефона")]
    [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон должен быть в формате +7XXXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;
}
