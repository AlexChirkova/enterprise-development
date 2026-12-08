namespace AutoService.Data.Seed;

public class SeedData
{
    public List<ClientDto> Clients { get; set; } = new();
    public List<CarDto> Cars { get; set; } = new();
    public List<MechanicDto> Mechanics { get; set; } = new();
    public List<WorkTypeDto> WorkTypes { get; set; } = new();
    public List<OrderDto> Orders { get; set; } = new();
}

public class ClientDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class CarDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string LicensePlate { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
}

public class MechanicDto
{
    public int Id { get; set; }
    public string PassportNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public int ExperienceYears { get; set; }
}

public class WorkTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Cost { get; set; }
    public long DurationMinutes { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int CarId { get; set; }
    public int MechanicId { get; set; }
    public List<int> WorkTypeIds { get; set; } = new();
    public DateTime ReceivedAt { get; set; }
    public DateTime? IssuedAt { get; set; }
}