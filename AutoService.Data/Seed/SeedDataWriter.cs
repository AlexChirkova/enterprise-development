using AutoService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Seed;

public static class SeedDataWriter
{
    public static async Task SeedAsync(AutoServiceDbContext db, SeedData data, CancellationToken ct = default)
    {
        var clients = new Dictionary<int, Client>();
        foreach (var dto in data.Clients)
        {
            var e = new Client { FullName = dto.FullName, Phone = dto.Phone };
            clients[dto.Id] = e;
            db.Clients.Add(e);
        }

        var cars = new Dictionary<int, Car>();
        foreach (var dto in data.Cars)
        {
            var e = new Car { LicensePlate = dto.LicensePlate, Brand = dto.Brand, Model = dto.Model, Year = dto.Year, Client = clients[dto.ClientId] };
            cars[dto.Id] = e;
            db.Cars.Add(e);
        }

        var mechanics = new Dictionary<int, Mechanic>();
        foreach (var dto in data.Mechanics)
        {
            var e = new Mechanic { PassportNumber = dto.PassportNumber, FullName = dto.FullName, Specialization = Enum.Parse<Specialization>(dto.Specialization), ExperienceYears = dto.ExperienceYears };
            mechanics[dto.Id] = e;
            db.Mechanics.Add(e);
        }

        var workTypes = new Dictionary<int, WorkType>();
        foreach (var dto in data.WorkTypes)
        {
            var e = new WorkType { Name = dto.Name, Category = Enum.Parse<Specialization>(dto.Category), Cost = dto.Cost, Duration = TimeSpan.FromMinutes(dto.DurationMinutes) };
            workTypes[dto.Id] = e;
            db.WorkTypes.Add(e);
        }

        foreach (var dto in data.Orders)
        {
            var e = new Order
            {
                Client = clients[dto.ClientId],
                Car = cars[dto.CarId],
                Mechanic = mechanics[dto.MechanicId],
                WorkTypes = dto.WorkTypeIds.Select(id => workTypes[id]).ToList(),
                ReceivedAt = DateTime.SpecifyKind(dto.ReceivedAt, DateTimeKind.Utc),
                IssuedAt = dto.IssuedAt is { } issued ? DateTime.SpecifyKind(issued, DateTimeKind.Utc) : null
            };
            db.Orders.Add(e);
        }

        await db.SaveChangesAsync(ct);
    }
}
