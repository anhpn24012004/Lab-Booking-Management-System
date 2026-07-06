using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Auth;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request);

    Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);
}
