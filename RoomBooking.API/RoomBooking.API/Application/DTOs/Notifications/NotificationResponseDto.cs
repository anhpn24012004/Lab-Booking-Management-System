namespace RoomBooking.API.Application.DTOs.Notifications;

public class NotificationResponseDto
{
    public int NotificationId { get; set; }

    public string Message { get; set; } = string.Empty;

    public int? RelatedBookingRequestId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}
