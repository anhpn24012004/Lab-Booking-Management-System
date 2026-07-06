using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Reports;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IReportService
{
    Task<Result<List<BookingStatusSummaryDto>>> GetBookingStatusSummaryAsync();

    Task<Result<List<RoomUsageReportDto>>> GetRoomUsageAsync();

    Task<Result<List<MaintenanceRoomReportDto>>> GetMaintenanceRoomsAsync();
}
