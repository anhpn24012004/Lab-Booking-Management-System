using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Reports;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Enum;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<BookingStatusSummaryDto>>> GetBookingStatusSummaryAsync()
    {
        var items = await _unitOfWork.BookingRequests.Query()
            .GroupBy(x => x.Status)
            .Select(x => new BookingStatusSummaryDto
            {
                Status = x.Key,
                Count = x.Count()
            })
            .OrderBy(x => x.Status)
            .ToListAsync();

        return Result<List<BookingStatusSummaryDto>>.Success(items);
    }

    public async Task<Result<List<RoomUsageReportDto>>> GetRoomUsageAsync()
    {
        var items = await _unitOfWork.Rooms.Query()
            .Select(room => new RoomUsageReportDto
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName,
                TotalBookings = room.BookingRequests.Count,
                ApprovedBookings = room.BookingRequests.Count(x => x.Status == BookingStatus.Approved || x.Status == BookingStatus.Completed),
                TotalApprovedHours = room.BookingRequests
                    .Where(x => x.Status == BookingStatus.Approved || x.Status == BookingStatus.Completed)
                    .Sum(x => (double)EF.Functions.DateDiffMinute(x.StartTime, x.EndTime) / 60)
            })
            .OrderByDescending(x => x.TotalBookings)
            .ToListAsync();

        return Result<List<RoomUsageReportDto>>.Success(items);
    }

    public async Task<Result<List<MaintenanceRoomReportDto>>> GetMaintenanceRoomsAsync()
    {
        var now = DateTime.UtcNow;
        var items = await _unitOfWork.Rooms.Query()
            .Where(room => room.Status == RoomStatus.Maintenance || room.MaintenanceSchedules.Any())
            .Select(room => new MaintenanceRoomReportDto
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName,
                Location = room.Location,
                Status = room.Status,
                MaintenanceScheduleCount = room.MaintenanceSchedules.Count,
                NextMaintenanceStartTime = room.MaintenanceSchedules
                    .Where(x => x.EndTime >= now)
                    .OrderBy(x => x.StartTime)
                    .Select(x => (DateTime?)x.StartTime)
                    .FirstOrDefault()
            })
            .OrderBy(x => x.RoomName)
            .ToListAsync();

        return Result<List<MaintenanceRoomReportDto>>.Success(items);
    }
}
