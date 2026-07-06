namespace RoomBooking.API.Application.DTOs.Reports;

public class RoomUsageReportDto
{
    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public int TotalBookings { get; set; }

    public int ApprovedBookings { get; set; }

    public double TotalApprovedHours { get; set; }
}
