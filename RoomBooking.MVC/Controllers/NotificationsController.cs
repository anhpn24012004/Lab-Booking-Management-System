using Microsoft.AspNetCore.Mvc;
using RoomBooking.MVC.Models.Notifications;
using RoomBooking.MVC.Services;

namespace RoomBooking.MVC.Controllers;

public class NotificationsController : Controller
{
    private readonly NotificationApiService _notificationApiService;

    public NotificationsController(NotificationApiService notificationApiService)
    {
        _notificationApiService = notificationApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _notificationApiService.GetMyAsync();
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message;
        }

        return View(result.Data ?? new List<NotificationViewModel>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _notificationApiService.MarkAsReadAsync(id);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Open(int id, int? bookingRequestId)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _notificationApiService.MarkAsReadAsync(id);

        if (bookingRequestId.HasValue)
        {
            return RedirectToAction("Details", "BookingRequests", new { id = bookingRequestId.Value });
        }

        if (IsStaffOrAdmin())
        {
            return RedirectToAction("Index", "BookingRequests");
        }

        return RedirectToAction("MyBookings", "BookingRequests");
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
}
