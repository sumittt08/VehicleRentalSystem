namespace VehicleRentalApi.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Navigation property
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}