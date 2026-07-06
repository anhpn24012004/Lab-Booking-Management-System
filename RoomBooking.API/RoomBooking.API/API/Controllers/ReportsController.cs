using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "StaffOrAdmin")]
[Route("api/[controller]")]
[Produces("application/json", "application/xml")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("booking-status-summary")]
    public async Task<IActionResult> GetBookingStatusSummary()
    {
        var result = await _reportService.GetBookingStatusSummaryAsync();
        return result.ToActionResult(this);
    }

    [HttpGet("room-usage")]
    public async Task<IActionResult> GetRoomUsage()
    {
        var result = await _reportService.GetRoomUsageAsync();
        return result.ToActionResult(this);
    }

    [HttpGet("maintenance-rooms")]
    public async Task<IActionResult> GetMaintenanceRooms()
    {
        var result = await _reportService.GetMaintenanceRoomsAsync();
        return result.ToActionResult(this);
    }
}
