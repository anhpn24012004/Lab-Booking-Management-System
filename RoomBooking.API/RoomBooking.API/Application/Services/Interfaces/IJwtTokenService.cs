using RoomBooking.API.Domain.Entities;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(ApplicationUser user);
}
