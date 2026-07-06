using System.ComponentModel.DataAnnotations;

namespace RoomBooking.MVC.Models.BookingRequests;

public class RejectBookingRequestViewModel
{
    [Required]
    [MaxLength(255)]
    public string Reason { get; set; } = string.Empty;
}
