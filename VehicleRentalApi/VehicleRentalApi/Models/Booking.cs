namespace VehicleRentalApi.Models;

public class Booking
{
    public int Id { get; set; }

    // Foreign Key to User
    public int UserId { get; set; }
    public User? User { get; set; }

    // Foreign Key to Vehicle
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = "Confirmed";
}