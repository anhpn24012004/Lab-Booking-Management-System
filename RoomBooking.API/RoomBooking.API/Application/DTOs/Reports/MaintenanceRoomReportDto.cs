using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Application.DTOs.Reports;

public class MaintenanceRoomReportDto
{
    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public RoomStatus Status { get; set; }

    public int MaintenanceScheduleCount { get; set; }

    public DateTime? NextMaintenanceStartTime { get; set; }
}
