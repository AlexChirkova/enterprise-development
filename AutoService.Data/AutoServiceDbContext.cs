using AutoService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data;

public class AutoServiceDbContext : DbContext
{
    public AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();
    public DbSet<WorkType> WorkTypes => Set<WorkType>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Mechanic>()
            .Property(m => m.Specialization)
            .HasConversion<string>();

        mb.Entity<WorkType>()
            .Property(w => w.Category)
            .HasConversion<string>();

        mb.Entity<WorkType>()
            .Property(w => w.Duration)
            .HasConversion(
                v => v.TotalMinutes,
                v => TimeSpan.FromMinutes(v));


        mb.Entity<Car>()
            .HasIndex(c => c.LicensePlate)
            .IsUnique();

        mb.Entity<Car>()
            .HasOne(c => c.Client)
            .WithMany(cl => cl.Cars)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Order>()
            .HasOne(o => o.Client).WithMany(c => c.Orders)
            .HasForeignKey(o => o.ClientId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Order>()
            .HasOne(o => o.Car).WithMany()
            .HasForeignKey(o => o.CarId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Order>()
            .HasOne(o => o.Mechanic).WithMany(m => m.Orders)
            .HasForeignKey(o => o.MechanicId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Order>()
            .HasMany(o => o.WorkTypes).WithMany(w => w.Orders)
            .UsingEntity(j => j.ToTable("OrderWorkTypes"));
    }
}