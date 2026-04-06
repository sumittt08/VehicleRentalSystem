using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleRentalApi.Data;
using VehicleRentalApi.Models;
using VehicleRentalApi.DTOs;

namespace VehicleRentalApi.Controllers;

// 1. ADD [Authorize] HERE so every endpoint requires a valid JWT Token by default
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    // 1. CREATE A BOOKING (Customer)
    // POST: api/Bookings
    // Note: It inherits the class-level [Authorize], so any logged-in user can book.
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto request)
    {
        // Validation 1: Check dates
        if (request.StartDate >= request.EndDate)
        {
            return BadRequest("End date must be after the start date.");
        }

        // Validation 2: Check if vehicle exists and is globally available
        var vehicle = await _context.Vehicles.FindAsync(request.VehicleId);
        if (vehicle == null || !vehicle.IsAvailable)
        {
            return BadRequest("Vehicle is not available.");
        }

        // Validation 3: Prevent Double-Booking
        var isDoubleBooked = await _context.Bookings.AnyAsync(b =>
            b.VehicleId == request.VehicleId &&
            b.Status == "Confirmed" &&
            request.StartDate < b.EndDate &&
            request.EndDate > b.StartDate);

        if (isDoubleBooked)
        {
            return BadRequest("Vehicle is already booked for the selected dates.");
        }

        // Calculate Cost: (Number of Days * Price Per Day)
        var totalDays = (request.EndDate - request.StartDate).Days;
        if (totalDays == 0) totalDays = 1; // Minimum 1 day charge
        var totalCost = totalDays * vehicle.PricePerDay;

        // Manual Mapping
        var booking = new Booking
        {
            UserId = request.UserId,
            VehicleId = request.VehicleId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalCost = totalCost,
            Status = "Confirmed"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Booking successful!", bookingId = booking.Id, totalCost = totalCost });
    }

    // 2. VIEW RENTAL HISTORY (Customer)
    // GET: api/Bookings/user/{userId}
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserBookings(int userId)
    {
        var bookings = await _context.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.User)
            .Where(b => b.UserId == userId)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                CustomerName = b.User!.FullName,
                VehicleDetails = b.Vehicle!.Model + " (" + b.Vehicle.Type + ")",
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                TotalCost = b.TotalCost,
                Status = b.Status
            })
            .ToListAsync();

        return Ok(bookings);
    }

    // 3. MONITOR RENTAL ACTIVITY (Admin Dashboard)
    // GET: api/Bookings
    // 2. ADD [Authorize(Roles = "Admin")] HERE to lock this down to Admins only
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllBookings()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Vehicle)
            .Include(b => b.User)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                CustomerName = b.User!.FullName,
                VehicleDetails = b.Vehicle!.Model + " (" + b.Vehicle.Type + ")",
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                TotalCost = b.TotalCost,
                Status = b.Status
            })
            .OrderByDescending(b => b.StartDate)
            .ToListAsync();

        return Ok(bookings);
    }

    // 4. CANCEL BOOKING WITH 10% PENALTY (Customer/Business Logic)
    // PATCH: api/Bookings/{id}/cancel
    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound("Booking not found.");

        if (booking.Status == "Cancelled")
            return BadRequest("This booking is already cancelled.");

        // Business Logic: 10% Penalty
        var penalty = booking.TotalCost * 0.10m;

        booking.Status = "Cancelled";
        booking.TotalCost = penalty; // Adjust the bill to only charge the penalty

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Booking cancelled successfully.",
            penaltyCharged = penalty
        });
    }
}