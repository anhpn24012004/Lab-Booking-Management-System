using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Notifications;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<NotificationResponseDto>>> GetMyAsync(string userId)
    {
        var items = await _unitOfWork.Notifications.Query()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => ToResponse(x))
            .ToListAsync();

        return Result<List<NotificationResponseDto>>.Success(items);
    }

    public async Task<Result<NotificationResponseDto>> MarkAsReadAsync(int id, string userId)
    {
        var notification = await _unitOfWork.Notifications.Query()
            .FirstOrDefaultAsync(x => x.NotificationId == id);

        if (notification == null)
        {
            return Result<NotificationResponseDto>.Failure("Notification not found.", StatusCodes.Status404NotFound);
        }

        if (notification.UserId != userId)
        {
            return Result<NotificationResponseDto>.Failure("You can only read your own notifications.", StatusCodes.Status403Forbidden);
        }

        notification.IsRead = true;
        _unitOfWork.Notifications.Update(notification);
        await _unitOfWork.SaveChangesAsync();

        return Result<NotificationResponseDto>.Success(ToResponse(notification), "Notification marked as read.");
    }

    private static NotificationResponseDto ToResponse(Notification notification)
    {
        return new NotificationResponseDto
        {
            NotificationId = notification.NotificationId,
            Message = notification.Message,
            RelatedBookingRequestId = notification.RelatedBookingRequestId,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }
}
