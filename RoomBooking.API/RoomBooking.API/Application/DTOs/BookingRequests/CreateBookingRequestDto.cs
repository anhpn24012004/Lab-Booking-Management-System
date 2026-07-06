using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Application.DTOs.BookingRequests;

public class CreateBookingRequestDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    [Range(1, int.MaxValue)]
    public int ParticipantCount { get; set; }

    [Required]
    [MaxLength(255)]
    public string Purpose { get; set; } = string.Empty;
}
