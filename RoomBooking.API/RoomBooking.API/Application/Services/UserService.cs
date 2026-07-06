using Microsoft.AspNetCore.Identity;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Users;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Entities;

namespace RoomBooking.API.Application.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<List<UserResponseDto>>> GetAllAsync()
    {
        var users = _userManager.Users.OrderBy(x => x.Email).ToList();
        var response = new List<UserResponseDto>();

        foreach (var user in users)
        {
            response.Add(await ToResponseAsync(user));
        }

        return Result<List<UserResponseDto>>.Success(response);
    }

    public async Task<Result<UserResponseDto>> GetByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return Result<UserResponseDto>.Failure("User not found.", StatusCodes.Status404NotFound);
        }

        return Result<UserResponseDto>.Success(await ToResponseAsync(user));
    }

    public async Task<Result<UserResponseDto>> ActivateAsync(string id)
    {
        return await SetActiveStatusAsync(id, true);
    }

    public async Task<Result<UserResponseDto>> DeactivateAsync(string id)
    {
        return await SetActiveStatusAsync(id, false);
    }

    private async Task<Result<UserResponseDto>> SetActiveStatusAsync(string id, bool isActive)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return Result<UserResponseDto>.Failure("User not found.", StatusCodes.Status404NotFound);
        }

        user.IsActive = isActive;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var message = string.Join(" ", result.Errors.Select(x => x.Description));
            return Result<UserResponseDto>.Failure(message, StatusCodes.Status400BadRequest);
        }

        return Result<UserResponseDto>.Success(
            await ToResponseAsync(user),
            isActive ? "User activated successfully." : "User deactivated successfully.");
    }

    private async Task<UserResponseDto> ToResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        return new UserResponseDto
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            IsActive = user.IsActive,
            Roles = roles.ToList()
        };
    }
}
