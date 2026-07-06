using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Users;
using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "UserStaffAdmin")]
[Route("api/[controller]")]
[Produces("application/json", "application/xml")]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyProfile()
    {
        var result = await _userService.GetProfileAsync(GetUserId());
        return result.ToActionResult(this);
    }

    [HttpPut("my")]
    [Consumes("application/json")]
    public async Task<IActionResult> UpdateMyProfile(UpdateProfileDto request)
    {
        var result = await _userService.UpdateProfileAsync(GetUserId(), request);
        return result.ToActionResult(this);
    }

    [HttpPut("my/password")]
    [Consumes("application/json")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto request)
    {
        var result = await _userService.ChangePasswordAsync(GetUserId(), request);
        return result.ToActionResult(this);
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
