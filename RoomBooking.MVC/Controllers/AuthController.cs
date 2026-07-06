using Microsoft.AspNetCore.Mvc;
using RoomBooking.MVC.Models.Auth;
using RoomBooking.MVC.Services;

namespace RoomBooking.MVC.Controllers;

public class AuthController : Controller
{
    private readonly AuthApiService _authApiService;

    public AuthController(AuthApiService authApiService)
    {
        _authApiService = authApiService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsLoggedIn())
        {
            return RedirectToAction("Index", "Rooms");
        }

        return View(new LoginRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authApiService.LoginAsync(model);
        if (!result.IsSuccess || result.Data == null)
        {
            ViewBag.Error = result.Message ?? "Login failed.";
            return View(model);
        }

        SaveUserSession(result.Data);
        return RedirectAfterLogin(result.Data.Role);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authApiService.RegisterAsync(model);
        if (!result.IsSuccess || result.Data == null)
        {
            ViewBag.Error = result.Message ?? "Register failed.";
            return View(model);
        }

        SaveUserSession(result.Data);
        return RedirectAfterLogin(result.Data.Role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private bool IsLoggedIn()
    {
        return !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Token"));
    }

    private void SaveUserSession(AuthResponseViewModel auth)
    {
        HttpContext.Session.SetString("Token", auth.Token);
        HttpContext.Session.SetString("UserId", auth.UserId);
        HttpContext.Session.SetString("Email", auth.Email);
        HttpContext.Session.SetString("FullName", auth.FullName);
        HttpContext.Session.SetString("Role", auth.Role);
    }

    private IActionResult RedirectAfterLogin(string role)
    {
        if (role == "Admin" || role == "Staff")
        {
            return RedirectToAction("Index", "BookingRequests");
        }

        return RedirectToAction("Index", "Rooms");
    }
}
