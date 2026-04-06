using Microsoft.EntityFrameworkCore;
using VehicleRentalApi.Models;

namespace VehicleRentalApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure decimal precision to avoid EF Core warnings
        modelBuilder.Entity<Booking>()
            .Property(b => b.TotalCost)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Vehicle>()
            .Property(v => v.PricePerDay)
            .HasColumnType("decimal(18,2)");

        // Seed a default Admin User (Database Design marks)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "System Admin",
                Email = "admin@rental.com",
                PasswordHash = "TEMPHASH_REPLACEME",
                Role = "Admin"
            }
        );
    }
}