using Microsoft.AspNetCore.Mvc;
using RoomBooking.MVC.Models.Rooms;
using RoomBooking.MVC.Services;

namespace RoomBooking.MVC.Controllers;

public class RoomsController : Controller
{
    private readonly RoomApiService _roomApiService;

    public RoomsController(RoomApiService roomApiService)
    {
        _roomApiService = roomApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? status, int? typeId)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _roomApiService.GetRoomsAsync(search, status, typeId);
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
        }

        return View(new RoomSearchViewModel
        {
            Search = search,
            Status = status,
            TypeId = typeId,
            Rooms = result.Data?.Items ?? new List<RoomViewModel>()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _roomApiService.GetByIdAsync(id);
        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = result.Message ?? "Room not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!CanManageRooms())
        {
            return RedirectToAction(nameof(Index));
        }

        return View(new RoomViewModel { Status = 0, RoomTypeId = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoomViewModel model)
    {
        if (!CanManageRooms())
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _roomApiService.CreateAsync(model);
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!CanManageRooms())
        {
            return RedirectToAction(nameof(Index));
        }

        var result = await _roomApiService.GetByIdAsync(id);
        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = result.Message ?? "Room not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RoomViewModel model)
    {
        if (!CanManageRooms())
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _roomApiService.UpdateAsync(id, model);
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
        {
            return RedirectToAction(nameof(Index));
        }

        var result = await _roomApiService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private bool EnsureLoggedIn()
    {
        return !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Token"));
    }

    private bool CanManageRooms()
    {
        var role = HttpContext.Session.GetString("Role");
        return role == "Admin" || role == "Staff";
    }
}
