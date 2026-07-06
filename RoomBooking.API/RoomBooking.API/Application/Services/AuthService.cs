using Microsoft.AspNetCore.Identity;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Auth;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Entities;

namespace RoomBooking.API.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Result<AuthResponseDto>.Failure("Invalid email or password.", StatusCodes.Status401Unauthorized);
        }

        if (!user.IsActive)
        {
            return Result<AuthResponseDto>.Failure("User account is inactive.", StatusCodes.Status403Forbidden);
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded)
        {
            return Result<AuthResponseDto>.Failure("Invalid email or password.", StatusCodes.Status401Unauthorized);
        }

        return Result<AuthResponseDto>.Success(await BuildAuthResponseAsync(user));
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return Result<AuthResponseDto>.Failure("Email is already registered.", StatusCodes.Status409Conflict);
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName.Trim(),
            EmailConfirmed = true,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var message = string.Join(" ", createResult.Errors.Select(x => x.Description));
            return Result<AuthResponseDto>.Failure(message, StatusCodes.Status400BadRequest);
        }

        await _userManager.AddToRoleAsync(user, "User");

        return Result<AuthResponseDto>.Success(
            await BuildAuthResponseAsync(user),
            "Register successfully.",
            StatusCodes.Status201Created);
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            Token = await _jwtTokenService.GenerateTokenAsync(user),
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Role = roles.FirstOrDefault() ?? "User"
        };
    }
}
