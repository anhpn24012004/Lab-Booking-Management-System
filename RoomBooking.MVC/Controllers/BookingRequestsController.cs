using Microsoft.AspNetCore.Mvc;
using RoomBooking.MVC.Models.BookingRequests;
using RoomBooking.MVC.Services;

namespace RoomBooking.MVC.Controllers;

public class BookingRequestsController : Controller
{
    private readonly BookingRequestApiService _bookingRequestApiService;
    private readonly RoomApiService _roomApiService;

    public BookingRequestsController(BookingRequestApiService bookingRequestApiService, RoomApiService roomApiService)
    {
        _bookingRequestApiService = bookingRequestApiService;
        _roomApiService = roomApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!IsStaffOrAdmin())
        {
            return RedirectToAction(nameof(MyBookings));
        }

        var result = await _bookingRequestApiService.GetAllAsync();
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
        }

        return View(result.Data ?? new List<BookingRequestViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> MyBookings()
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _bookingRequestApiService.GetMyAsync();
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
        }

        return View(result.Data ?? new List<BookingRequestViewModel>());
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? roomId)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = new CreateBookingRequestViewModel { RoomId = roomId ?? 0 };
        await PopulateRoomOptionsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingRequestViewModel model)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            await PopulateRoomOptionsAsync(model);
            return View(model);
        }

        var result = await _bookingRequestApiService.CreateAsync(model);
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
            await PopulateRoomOptionsAsync(model);
            return View(model);
        }

        return RedirectToAction(nameof(MyBookings));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _bookingRequestApiService.GetByIdAsync(id);
        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = result.Message ?? "Booking request not found.";
            return RedirectToAction(nameof(MyBookings));
        }

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        if (!IsStaffOrAdmin())
        {
            return RedirectToAction(nameof(MyBookings));
        }

        await StoreWorkflowResultAsync(_bookingRequestApiService.ApproveAsync(id));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        if (!IsStaffOrAdmin())
        {
            return RedirectToAction(nameof(MyBookings));
        }

        await StoreWorkflowResultAsync(_bookingRequestApiService.RejectAsync(id, new RejectBookingRequestViewModel { Reason = reason }));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        if (!IsStaffOrAdmin())
        {
            return RedirectToAction(nameof(MyBookings));
        }

        await StoreWorkflowResultAsync(_bookingRequestApiService.CompleteAsync(id));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        await StoreWorkflowResultAsync(_bookingRequestApiService.CancelAsync(id));
        return RedirectToAction(nameof(MyBookings));
    }

    private async Task StoreWorkflowResultAsync(Task<Models.ApiResult<BookingRequestViewModel>> action)
    {
        var result = await action;
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Message;
        }
    }

    private bool EnsureLoggedIn()
    {
        return !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Token"));
    }

    private bool IsStaffOrAdmin()
    {
        var role = HttpContext.Session.GetString("Role");
        return role == "Admin" || role == "Staff";
    }

    private async Task PopulateRoomOptionsAsync(CreateBookingRequestViewModel model)
    {
        var roomsResult = await _roomApiService.GetRoomsAsync(null, null, null);
        var rooms = roomsResult.Data?.Items ?? new List<Models.Rooms.RoomViewModel>();

        model.Rooms = rooms
            .OrderBy(x => x.RoomName)
            .Select(x => new BookingRoomOptionViewModel
            {
                RoomId = x.RoomId,
                RoomName = x.RoomName,
                Location = x.Location,
                Capacity = x.Capacity
            })
            .ToList();

        var selectedRoom = rooms.FirstOrDefault(x => x.RoomId == model.RoomId);
        if (selectedRoom != null)
        {
            model.RoomName = selectedRoom.RoomName;
            model.RoomLocation = selectedRoom.Location;
            model.RoomCapacity = selectedRoom.Capacity;
        }
    }
}
