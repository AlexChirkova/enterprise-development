using AutoService.Contracts.Dto;
using AutoService.Domain.Entities;

namespace AutoService.Application.Mapping;

/// <summary>
/// Преобразование автомобиля в DTO
/// </summary>
public static class CarMapping
{
    /// <summary>
    /// Создаёт DTO автомобиля. Владелец должен быть загружен
    /// </summary>
    /// <param name="car">Автомобиль</param>
    public static CarDto ToDto(this Car car)
    {
        return new CarDto
        {
            Id = car.Id,
            LicensePlate = car.LicensePlate,
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            OwnerId = car.OwnerId,
            OwnerFullName = car.Owner.FullName
        };
    }
}
