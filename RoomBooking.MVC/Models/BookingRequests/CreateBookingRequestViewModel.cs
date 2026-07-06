using System.ComponentModel.DataAnnotations;

namespace RoomBooking.MVC.Models.BookingRequests;

public class CreateBookingRequestViewModel
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public string RoomLocation { get; set; } = string.Empty;

    public int? RoomCapacity { get; set; }

    public List<BookingRoomOptionViewModel> Rooms { get; set; } = new();

    public DateTime StartTime { get; set; } = DateTime.Now.AddDays(1);

    public DateTime EndTime { get; set; } = DateTime.Now.AddDays(1).AddHours(2);

    [Range(1, int.MaxValue)]
    public int ParticipantCount { get; set; }

    [Required]
    [MaxLength(255)]
    public string Purpose { get; set; } = string.Empty;
}

public class BookingRoomOptionViewModel
{
    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }
}
