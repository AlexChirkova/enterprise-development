using AutoService.Data.Entities;
using Bogus;

namespace AutoService.Data.Seed;

public static class BogusDataFactory
{
    public static SeedData Generate(int count = 10)
    {
        //Randomizer.Seed = new Random(1337);
        var specializations = Enum.GetNames<Specialization>();

        var clientFaker = new Faker<ClientDto>("ru")
            .RuleFor(c => c.Id, f => f.IndexFaker + 1)
            .RuleFor(c => c.FullName, f => f.Name.FullName())
            .RuleFor(c => c.Phone, f => f.Phone.PhoneNumber("+7 (###) ###-##-##"));
        var clients = clientFaker.Generate(count);

        var brands = new[] { "Toyota", "BMW", "Audi", "Kia", "Lada", "Ford", "Hyundai", "Renault" };
        var carFaker = new Faker<CarDto>("ru")
            .RuleFor(c => c.Id, f => f.IndexFaker + 1)
            .RuleFor(c => c.ClientId, f => f.PickRandom(clients).Id)
            .RuleFor(c => c.LicensePlate, f => f.Random.Replace("?###??").ToUpperInvariant() + f.Random.Int(10, 99))
            .RuleFor(c => c.Brand, f => f.PickRandom(brands))
            .RuleFor(c => c.Model, f => f.Vehicle.Model())
            .RuleFor(c => c.Year, f => f.Random.Int(2005, DateTime.UtcNow.Year));
        var cars = carFaker.Generate(count);

        var mechanicFaker = new Faker<MechanicDto>("ru")
            .RuleFor(m => m.Id, f => f.IndexFaker + 1)
            .RuleFor(m => m.PassportNumber, f => f.Random.Replace("#### ######"))
            .RuleFor(m => m.FullName, f => f.Name.FullName())
            .RuleFor(m => m.Specialization, f => f.PickRandom(specializations))
            .RuleFor(m => m.ExperienceYears, f => f.Random.Int(1, 30));
        var mechanics = mechanicFaker.Generate(count);

        var workNames = new[] { "Замена масла", "Замена тормозных колодок", "Диагностика двигателя", "Ремонт подвески", "Замена ремня ГРМ", "Шиномонтаж", "Ремонт КПП", "Замена аккумулятора" };
        var workTypeFaker = new Faker<WorkTypeDto>("ru")
            .RuleFor(w => w.Id, f => f.IndexFaker + 1)
            .RuleFor(w => w.Name, f => f.PickRandom(workNames))
            .RuleFor(w => w.Category, f => f.PickRandom(specializations))
            .RuleFor(w => w.Cost, f => decimal.Round(f.Random.Decimal(500, 20000), 2))
            .RuleFor(w => w.DurationMinutes, f => f.PickRandom(30, 60, 120, 180, 240));
        var workTypes = workTypeFaker.Generate(count);

        var orderFaker = new Faker<OrderDto>("ru")
            .RuleFor(o => o.Id, f => f.IndexFaker + 1)
            .RuleFor(o => o.ClientId, f => f.PickRandom(clients).Id)
            .RuleFor(o => o.CarId, f => f.PickRandom(cars).Id)
            .RuleFor(o => o.MechanicId, f => f.PickRandom(mechanics).Id)
            .RuleFor(o => o.WorkTypeIds, f => f.PickRandom(workTypes, f.Random.Int(1, 3)).Select(w => w.Id).ToList())
            .RuleFor(o => o.ReceivedAt, f => f.Date.Between(DateTime.UtcNow.AddMonths(-2), DateTime.UtcNow))
            .RuleFor(o => o.IssuedAt, (f, o) => f.Random.Bool(0.7f) ? o.ReceivedAt.AddDays(f.Random.Int(1, 5)) : null);
        var orders = orderFaker.Generate(count);

        return new SeedData { Clients = clients, Cars = cars, Mechanics = mechanics, WorkTypes = workTypes, Orders = orders };
    }
}