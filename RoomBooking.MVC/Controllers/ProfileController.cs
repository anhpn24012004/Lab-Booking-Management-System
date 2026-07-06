using Microsoft.AspNetCore.Mvc;
using RoomBooking.MVC.Models.Profile;
using RoomBooking.MVC.Services;

namespace RoomBooking.MVC.Controllers;

public class ProfileController : Controller
{
    private readonly ProfileApiService _profileApiService;

    public ProfileController(ProfileApiService profileApiService)
    {
        _profileApiService = profileApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _profileApiService.GetMyProfileAsync();
        if (!result.IsSuccess || result.Data == null)
        {
            ViewBag.Error = result.Message ?? "Cannot load profile.";
            return View(new ProfileViewModel());
        }

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _profileApiService.GetMyProfileAsync();
        if (!result.IsSuccess || result.Data == null)
        {
            TempData["Error"] = result.Message ?? "Cannot load profile.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _profileApiService.UpdateMyProfileAsync(model);
        if (!result.IsSuccess || result.Data == null)
        {
            ViewBag.Error = result.Message ?? "Update profile failed.";
            return View(model);
        }

        HttpContext.Session.SetString("FullName", result.Data.FullName);
        HttpContext.Session.SetString("Email", result.Data.Email);
        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!EnsureLoggedIn())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _profileApiService.ChangePasswordAsync(model);
        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Message ?? "Change password failed.";
            return View(model);
        }

        TempData["Success"] = result.Message ?? "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }

    private bool EnsureLoggedIn()
    {
        return !string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Token"));
    }
}
