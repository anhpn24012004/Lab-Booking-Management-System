using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "UserStaffAdmin")]
[Route("api/[controller]")]
[Produces("application/json", "application/xml")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy()
    {
        var result = await _notificationService.GetMyAsync(GetUserId());
        return result.ToActionResult(this);
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var result = await _notificationService.MarkAsReadAsync(id, GetUserId());
        return result.ToActionResult(this);
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
