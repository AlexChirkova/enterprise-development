using AutoService.Domain.Entities;
using AutoService.Domain.Enums;

namespace AutoService.Domain.Seeds;

/// <summary>
/// Начальные данные автосервиса: клиенты, автомобили, механики, виды работ и заказы
/// </summary>
public class AutoServiceData
{
    /// <summary>
    /// Клиенты
    /// </summary>
    public IReadOnlyList<Client> Clients { get; }

    /// <summary>
    /// Автомобили клиентов
    /// </summary>
    public IReadOnlyList<Car> Cars { get; }

    /// <summary>
    /// Механики
    /// </summary>
    public IReadOnlyList<Mechanic> Mechanics { get; }

    /// <summary>
    /// Виды работ
    /// </summary>
    public IReadOnlyList<WorkType> WorkTypes { get; }

    /// <summary>
    /// Заказы
    /// </summary>
    public IReadOnlyList<Order> Orders { get; }

    /// <summary>
    /// Создаёт связанный набор начальных данных
    /// </summary>
    public AutoServiceData()
    {
        Clients =
        [
            new() { Id = 1, FullName = "Морозова Ирина Павловна", Phone = "+79171234501" },
            new() { Id = 2, FullName = "Борисов Денис Олегович", Phone = "+79272345602" },
            new() { Id = 3, FullName = "Воронцов Глеб Андреевич", Phone = "+79373456703" },
            new() { Id = 4, FullName = "Гаврилова Нина Сергеевна", Phone = "+79174567804" },
            new() { Id = 5, FullName = "Яшин Тимур Ильич", Phone = "+79275678905" },
            new() { Id = 6, FullName = "Ефимова Вера Николаевна", Phone = "+79376789006" },
            new() { Id = 7, FullName = "Жданов Роман Петрович", Phone = "+79177890107" },
            new() { Id = 8, FullName = "Абрамова Дарья Михайловна", Phone = "+79278901208" },
            new() { Id = 9, FullName = "Исаев Марк Артёмович", Phone = "+79379012309" },
            new() { Id = 10, FullName = "Карпова Алина Евгеньевна", Phone = "+79170123410" }
        ];

        Cars =
        [
            CreateCar(1, "А123ВС163", "Lada", "Vesta", 2019, ownerId: 1),
            CreateCar(2, "В456ЕК163", "Kia", "Rio", 2017, ownerId: 2),
            CreateCar(3, "Е789МН163", "Toyota", "Camry", 2021, ownerId: 3),
            CreateCar(4, "К321ОР163", "Hyundai", "Creta", 2020, ownerId: 4),
            CreateCar(5, "М654РС163", "Renault", "Duster", 2016, ownerId: 5),
            CreateCar(6, "Н987СТ163", "Skoda", "Rapid", 2018, ownerId: 6),
            CreateCar(7, "О147ТУ163", "Volkswagen", "Tiguan", 2022, ownerId: 7),
            CreateCar(8, "Р258УХ163", "Nissan", "X-Trail", 2015, ownerId: 8),
            CreateCar(9, "С369ХА163", "Mazda", "CX-5", 2019, ownerId: 9),
            CreateCar(10, "Т741АВ163", "Chery", "Tiggo 7 Pro", 2023, ownerId: 10),
            CreateCar(11, "У852ВЕ163", "Lada", "Largus", 2014, ownerId: 1),
            CreateCar(12, "Х963ЕК163", "Geely", "Coolray", 2024, ownerId: 2),
            CreateCar(13, "А159МО163", "BMW", "X3", 2017, ownerId: 3)
        ];

        Mechanics =
        [
            CreateMechanic(1, "3612 458301", "Сергеев Олег Викторович", Specialization.EngineRepair, years: 14),
            CreateMechanic(2, "3615 902117", "Тимофеев Артур Ильич", Specialization.EngineRepair, years: 6),
            CreateMechanic(3, "3609 334820", "Гусев Николай Петрович", Specialization.Suspension, years: 9),
            CreateMechanic(4, "3618 771045", "Жуков Евгений Андреевич", Specialization.Suspension, years: 3),
            CreateMechanic(5, "3611 208936", "Захаров Виталий Романович", Specialization.Transmission, years: 11),
            CreateMechanic(6, "3620 563712", "Ершов Кирилл Денисович", Specialization.Transmission, years: 2),
            CreateMechanic(7, "3614 117594", "Медведев Степан Олегович", Specialization.Electrical, years: 8),
            CreateMechanic(8, "3616 840263", "Комаров Илья Сергеевич", Specialization.Electrical, years: 5),
            CreateMechanic(9, "3610 692478", "Белов Антон Юрьевич", Specialization.BodyWork, years: 12),
            CreateMechanic(10, "3619 425081", "Титов Глеб Максимович", Specialization.Diagnostics, years: 4)
        ];

        WorkTypes =
        [
            CreateWorkType(1, "Замена масла в двигателе", Specialization.EngineRepair, 1500m, minutes: 40),
            CreateWorkType(2, "Замена ремня ГРМ", Specialization.EngineRepair, 7500m, minutes: 180),
            CreateWorkType(3, "Замена масла в коробке передач", Specialization.Transmission, 2800m, minutes: 60),
            CreateWorkType(4, "Замена сцепления", Specialization.Transmission, 12000m, minutes: 240),
            CreateWorkType(5, "Замена амортизаторов", Specialization.Suspension, 6400m, minutes: 150),
            CreateWorkType(6, "Замена сайлентблоков", Specialization.Suspension, 4200m, minutes: 120),
            CreateWorkType(7, "Замена аккумулятора", Specialization.Electrical, 900m, minutes: 20),
            CreateWorkType(8, "Ремонт стартера", Specialization.Electrical, 3600m, minutes: 90),
            CreateWorkType(9, "Покраска бампера", Specialization.BodyWork, 9000m, minutes: 300),
            CreateWorkType(10, "Компьютерная диагностика", Specialization.Diagnostics, 1800m, minutes: 45),
            CreateWorkType(11, "Развал-схождение", Specialization.Suspension, 2500m, minutes: 60),
            CreateWorkType(12, "Ремонт генератора", Specialization.Electrical, 4100m, minutes: 120)
        ];

        Orders =
        [
            CreateOrder(1, carId: 1, mechanicId: 1, [1], Utc(2026, 9, 2, 10, 0), Utc(2026, 9, 2, 16, 0)),
            CreateOrder(2, carId: 3, mechanicId: 10, [10], Utc(2026, 8, 14, 9, 30), Utc(2026, 8, 14, 12, 0)),
            CreateOrder(3, carId: 4, mechanicId: 2, [1], Utc(2026, 10, 6, 11, 0), Utc(2026, 10, 6, 15, 0)),
            CreateOrder(4, carId: 8, mechanicId: 7, [7, 8], Utc(2026, 10, 20, 9, 0), Utc(2026, 10, 21, 18, 0)),
            CreateOrder(5, carId: 11, mechanicId: 3, [5, 11], Utc(2026, 9, 25, 13, 0), Utc(2026, 9, 26, 17, 0)),
            CreateOrder(6, carId: 6, mechanicId: 1, [1, 2], Utc(2026, 9, 18, 15, 0), Utc(2026, 9, 19, 18, 0)),
            CreateOrder(7, carId: 2, mechanicId: 3, [6, 11], Utc(2026, 11, 3, 10, 0), Utc(2026, 11, 4, 12, 0)),
            CreateOrder(8, carId: 5, mechanicId: 3, [11], Utc(2026, 11, 5, 12, 0), Utc(2026, 11, 5, 16, 0)),
            CreateOrder(9, carId: 1, mechanicId: 10, [10], Utc(2026, 11, 10, 9, 0), Utc(2026, 11, 10, 11, 0)),
            CreateOrder(10, carId: 8, mechanicId: 8, [7, 12], Utc(2026, 11, 12, 14, 0), Utc(2026, 11, 13, 15, 0)),
            CreateOrder(11, carId: 6, mechanicId: 4, [11], Utc(2026, 11, 1, 0, 0), Utc(2026, 11, 1, 10, 0)),
            CreateOrder(12, carId: 13, mechanicId: 10, [10], Utc(2026, 11, 14, 11, 0), Utc(2026, 11, 14, 13, 0)),
            CreateOrder(13, carId: 8, mechanicId: 1, [1], Utc(2026, 11, 18, 10, 0), Utc(2026, 11, 18, 14, 0)),
            CreateOrder(14, carId: 8, mechanicId: 3, [6, 11], Utc(2026, 11, 25, 16, 0), null),
            CreateOrder(15, carId: 12, mechanicId: 3, [11], Utc(2026, 11, 20, 9, 0), Utc(2026, 11, 20, 13, 0)),
            CreateOrder(16, carId: 11, mechanicId: 1, [1], Utc(2026, 11, 27, 10, 0), null),
            CreateOrder(17, carId: 7, mechanicId: 9, [9], Utc(2026, 10, 28, 12, 0), Utc(2026, 10, 30, 18, 0)),
            CreateOrder(18, carId: 9, mechanicId: 5, [3, 4], Utc(2026, 10, 11, 8, 0), Utc(2026, 10, 13, 17, 0)),
            CreateOrder(19, carId: 10, mechanicId: 7, [7], Utc(2026, 11, 21, 17, 0), Utc(2026, 11, 21, 18, 0)),
            CreateOrder(20, carId: 4, mechanicId: 10, [10], Utc(2026, 12, 1, 0, 0), null)
        ];
    }

    /// <summary>
    /// Создаёт дату и время в UTC
    /// </summary>
    private static DateTime Utc(int year, int month, int day, int hour, int minute)
    {
        return new(year, month, day, hour, minute, 0, DateTimeKind.Utc);
    }

    /// <summary>
    /// Создаёт механика
    /// </summary>
    private static Mechanic CreateMechanic(int id, string passportNumber, string fullName,
        Specialization specialization, int years)
    {
        return new()
        {
            Id = id,
            PassportNumber = passportNumber,
            FullName = fullName,
            Specialization = specialization,
            ExperienceYears = years
        };
    }

    /// <summary>
    /// Создаёт вид работ
    /// </summary>
    private static WorkType CreateWorkType(int id, string name, Specialization category, decimal cost, int minutes)
    {
        return new()
        {
            Id = id,
            Name = name,
            Category = category,
            Cost = cost,
            Duration = TimeSpan.FromMinutes(minutes)
        };
    }

    /// <summary>
    /// Создаёт автомобиль и связывает его с владельцем
    /// </summary>
    private Car CreateCar(int id, string licensePlate, string brand, string model, int year, int ownerId)
    {
        return new()
        {
            Id = id,
            LicensePlate = licensePlate,
            Brand = brand,
            Model = model,
            Year = year,
            OwnerId = ownerId,
            Owner = Clients.Single(client => client.Id == ownerId)
        };
    }

    /// <summary>
    /// Создаёт заказ. Клиентом заказа становится владелец автомобиля
    /// </summary>
    private Order CreateOrder(int id, int carId, int mechanicId, int[] workTypeIds,
        DateTime receivedAt, DateTime? issuedAt)
    {
        var orderCar = Cars.Single(car => car.Id == carId);

        return new()
        {
            Id = id,
            CarId = carId,
            Car = orderCar,
            ClientId = orderCar.OwnerId,
            Client = orderCar.Owner,
            MechanicId = mechanicId,
            Mechanic = Mechanics.Single(mechanic => mechanic.Id == mechanicId),
            WorkTypes = [.. WorkTypes.Where(workType => workTypeIds.Contains(workType.Id))],
            ReceivedAt = receivedAt,
            IssuedAt = issuedAt
        };
    }
}
