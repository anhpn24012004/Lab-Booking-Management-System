namespace RoomBooking.MVC.Models.BookingRequests;

public class BookingRequestViewModel
{
    public int BookingRequestId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string UserFullName { get; set; } = string.Empty;

    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public int ParticipantCount { get; set; }

    public string Purpose { get; set; } = string.Empty;

    public int Status { get; set; }

    public string? RejectReason { get; set; }

    public string? ApprovedByUserId { get; set; }

    public string? ApprovedByFullName { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public string StatusName => Status switch
    {
        0 => "Pending",
        1 => "Approved",
        2 => "Rejected",
        3 => "Cancelled",
        4 => "Completed",
        _ => Status.ToString()
    };
}
