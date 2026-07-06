using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Notifications;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface INotificationService
{
    Task<Result<List<NotificationResponseDto>>> GetMyAsync(string userId);

    Task<Result<NotificationResponseDto>> MarkAsReadAsync(int id, string userId);
}
