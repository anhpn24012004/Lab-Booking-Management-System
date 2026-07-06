using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Controllers;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/[controller]")]
[Produces("application/json", "application/xml")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _userService.GetAllAsync();
        return result.ToActionResult(this);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _userService.GetByIdAsync(id);
        return result.ToActionResult(this);
    }

    [HttpPut("{id}/active")]
    public async Task<IActionResult> Activate(string id)
    {
        var result = await _userService.ActivateAsync(id);
        return result.ToActionResult(this);
    }

    [HttpPut("{id}/inactive")]
    public async Task<IActionResult> Deactivate(string id)
    {
        var result = await _userService.DeactivateAsync(id);
        return result.ToActionResult(this);
    }
}
