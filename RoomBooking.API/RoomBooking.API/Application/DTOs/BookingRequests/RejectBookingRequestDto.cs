using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Application.DTOs.BookingRequests;

public class RejectBookingRequestDto
{
    [Required]
    [MaxLength(255)]
    public string Reason { get; set; } = string.Empty;
}
