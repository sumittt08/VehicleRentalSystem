namespace VehicleRentalApi.DTOs;

public class VehicleCreateDto
{
    public string Type { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
}

public class VehicleResponseDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
}

public class VehicleAvailabilityDto
{
    public bool IsAvailable { get; set; }
}