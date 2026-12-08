namespace AutoService.Data.Entities;

public class Order
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car Car { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int MechanicId { get; set; }
    public Mechanic Mechanic { get; set; } = null!;

    public List<WorkType> WorkTypes { get; set; } = new();

    public DateTime ReceivedAt { get; set; }
    public DateTime? IssuedAt { get; set; }
}
