using AutoService.Data;
using AutoService.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;

namespace AutoService.Tests;

internal static class TestData
{
    public static AutoServiceDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<AutoServiceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AutoServiceDbContext(opts);
        Seed(db);
        return db;
    }

    private static void Seed(AutoServiceDbContext db)
    {
        var m1 = new Mechanic { FullName = "Иванов Иван", PassportNumber = "1234", Specialization = Specialization.EngineRepair, ExperienceYears = 5 };
        var m2 = new Mechanic { FullName = "Петров Пётр", PassportNumber = "2345", Specialization = Specialization.EngineRepair, ExperienceYears = 10 };
        var m3 = new Mechanic { FullName = "Сидоров Сидор", PassportNumber = "3456", Specialization = Specialization.Suspension, ExperienceYears = 3 };
        var m4 = new Mechanic { FullName = "Козлов Кирилл", PassportNumber = "4567", Specialization = Specialization.Suspension, ExperienceYears = 7 };
        db.Mechanics.AddRange(m1, m2, m3, m4);

        var c1 = new Client { FullName = "Алексеев Алексей", Phone = "111" };
        var c2 = new Client { FullName = "Борисов Борис", Phone = "222" };
        var c3 = new Client { FullName = "Васильев Василий", Phone = "333" };
        db.Clients.AddRange(c1, c2, c3);

        var car1 = new Car { LicensePlate = "A001AA", Brand = "Toyota", Model = "Camry", Year = 2018, Client = c1 };
        var car2 = new Car { LicensePlate = "B002BB", Brand = "Kia", Model = "Rio", Year = 2020, Client = c2 };
        var car3 = new Car { LicensePlate = "C003CC", Brand = "BMW", Model = "X5", Year = 2021, Client = c3 };
        db.Cars.AddRange(car1, car2, car3);

        var w1 = new WorkType { Name = "Замена масла", Category = Specialization.EngineRepair, Cost = 1500m, Duration = TimeSpan.FromMinutes(30) };
        var w2 = new WorkType { Name = "Замена колодок", Category = Specialization.Suspension, Cost = 3000m, Duration = TimeSpan.FromMinutes(60) };
        var w3 = new WorkType { Name = "Ремонт подвески", Category = Specialization.Suspension, Cost = 8000m, Duration = TimeSpan.FromMinutes(180) };
        db.WorkTypes.AddRange(w1, w2, w3);

        var now = DateTime.UtcNow;

        var o1 = new Order { Car = car1, Client = c1, Mechanic = m1, WorkTypes = new() { w1 }, ReceivedAt = now.AddDays(-2) };
        var o2 = new Order { Car = car1, Client = c1, Mechanic = m1, WorkTypes = new() { w1, w2 }, ReceivedAt = now.AddDays(-5) };

        var o3 = new Order { Car = car2, Client = c2, Mechanic = m3, WorkTypes = new() { w2 }, ReceivedAt = now.AddDays(-10) };

        var o4 = new Order { Car = car3, Client = c3, Mechanic = m4, WorkTypes = new() { w3, w1 }, ReceivedAt = now.AddMonths(-3) };

        db.Orders.AddRange(o1, o2, o3, o4);

        db.SaveChanges();
    }
}