using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Users;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IUserService
{
    Task<Result<List<UserResponseDto>>> GetAllAsync();

    Task<Result<UserResponseDto>> GetByIdAsync(string id);

    Task<Result<UserResponseDto>> GetProfileAsync(string userId);

    Task<Result<UserResponseDto>> UpdateProfileAsync(string userId, UpdateProfileDto request);

    Task<Result> ChangePasswordAsync(string userId, ChangePasswordDto request);

    Task<Result<UserResponseDto>> ActivateAsync(string id);

    Task<Result<UserResponseDto>> DeactivateAsync(string id);
}
