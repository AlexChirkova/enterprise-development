using System.ComponentModel.DataAnnotations;
using AutoService.Contracts.Enums;

namespace AutoService.Contracts.Dto;

/// <summary>
/// Данные для создания и изменения механика
/// </summary>
public class MechanicEditDto
{
    /// <summary>
    /// Номер паспорта в формате 1234 567890
    /// </summary>
    [Required(ErrorMessage = "Укажите номер паспорта")]
    [RegularExpression(@"^\d{4} \d{6}$", ErrorMessage = "Номер паспорта должен быть в формате 1234 567890")]
    public string PassportNumber { get; set; } = string.Empty;

    /// <summary>
    /// ФИО механика
    /// </summary>
    [Required(ErrorMessage = "Укажите ФИО механика")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "ФИО должно содержать от 3 до 150 символов")]
    [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "ФИО не должно начинаться или заканчиваться пробелом")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Специализация
    /// </summary>
    [EnumDataType(typeof(SpecializationDto), ErrorMessage = "Указана несуществующая специализация")]
    public SpecializationDto Specialization { get; set; }

    /// <summary>
    /// Стаж работы в годах
    /// </summary>
    [Range(0, 60, ErrorMessage = "Стаж должен быть от 0 до 60 лет")]
    public int ExperienceYears { get; set; }
}
