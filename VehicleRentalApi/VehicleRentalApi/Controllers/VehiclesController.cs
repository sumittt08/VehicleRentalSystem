using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleRentalApi.Data;
using VehicleRentalApi.DTOs;
using VehicleRentalApi.Models;

namespace VehicleRentalApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;

    public VehiclesController(AppDbContext context)
    {
        _context = context;
    }

    // 1. DISPLAY AVAILABLE VEHICLES (For Customers to see what they can book)
    // GET: api/Vehicles/available
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableVehicles()
    {
        var vehicles = await _context.Vehicles
            .Where(v => v.IsAvailable)
            .Select(v => new VehicleResponseDto
            {
                Id = v.Id,
                Type = v.Type,
                Model = v.Model,
                PricePerDay = v.PricePerDay,
                IsAvailable = v.IsAvailable
            })
            .ToListAsync();

        return Ok(vehicles);
    }

    // 2. ADD VEHICLE DETAILS (For Admin Dashboard)
    // POST: api/Vehicles
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddVehicle([FromBody] VehicleCreateDto request)
    {
        // Manual Mapping DTO -> Entity
        var vehicle = new Vehicle
        {
            Type = request.Type,
            Model = request.Model,
            PricePerDay = request.PricePerDay,
            IsAvailable = true // Defaults to true when a new vehicle is bought/added
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Vehicle added successfully", vehicleId = vehicle.Id });
    }

    // 3. UPDATE VEHICLE AVAILABILITY (For Admin Dashboard / System logic)
    // PATCH: api/Vehicles/{id}/availability
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/availability")]
    public async Task<IActionResult> UpdateAvailability(int id, [FromBody] VehicleAvailabilityDto request)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound("Vehicle not found.");
        }

        vehicle.IsAvailable = request.IsAvailable;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Vehicle availability updated successfully." });
    }
}