namespace VehicleRentalApi.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer"; // 'Admin' or 'Customer'

    // Navigation property
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}