using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.BookingRequests;
using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "UserStaffAdmin")]
[Route("api/booking-requests")]
[Produces("application/json", "application/xml")]
public class BookingRequestsController : ControllerBase
{
    private readonly IBookingRequestService _bookingRequestService;

    public BookingRequestsController(IBookingRequestService bookingRequestService)
    {
        _bookingRequestService = bookingRequestService;
    }

    [HttpPost]
    [Consumes("application/json")]
    public async Task<IActionResult> Create(CreateBookingRequestDto request)
    {
        var result = await _bookingRequestService.CreateAsync(request, GetUserId());
        return result.ToActionResult(this);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy()
    {
        var result = await _bookingRequestService.GetMyAsync(GetUserId());
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _bookingRequestService.GetAllAsync();
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var canViewAll = User.IsInRole("Admin") || User.IsInRole("Staff");
        var result = await _bookingRequestService.GetByIdAsync(id, GetUserId(), canViewAll);
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPut("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _bookingRequestService.ApproveAsync(id, GetUserId());
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPut("{id:int}/reject")]
    [Consumes("application/json")]
    public async Task<IActionResult> Reject(int id, RejectBookingRequestDto request)
    {
        var result = await _bookingRequestService.RejectAsync(id, request, GetUserId());
        return result.ToActionResult(this);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _bookingRequestService.CancelAsync(id, GetUserId());
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPut("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var result = await _bookingRequestService.CompleteAsync(id, GetUserId());
        return result.ToActionResult(this);
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
