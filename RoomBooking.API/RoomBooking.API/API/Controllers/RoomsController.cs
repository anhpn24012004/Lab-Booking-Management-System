using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Rooms;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "UserStaffAdmin")]
[Route("api/[controller]")]
[Produces("application/json", "application/xml")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRooms(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] RoomStatus? status = null,
        [FromQuery] int? typeId = null)
    {
        var result = await _roomService.GetRoomsAsync(pageNumber, pageSize, search, status, typeId);
        return result.ToActionResult(this);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _roomService.GetByIdAsync(id);
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPost]
    [Consumes("application/json")]
    public async Task<IActionResult> Create(CreateRoomDto request)
    {
        var result = await _roomService.CreateAsync(request);
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "StaffOrAdmin")]
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    public async Task<IActionResult> Update(int id, UpdateRoomDto request)
    {
        var result = await _roomService.UpdateAsync(id, request);
        return result.ToActionResult(this);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _roomService.DeleteAsync(id);
        return result.ToActionResult(this);
    }
}
