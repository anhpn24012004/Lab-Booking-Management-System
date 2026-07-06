using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Application.DTOs.Reports;

public class BookingStatusSummaryDto
{
    public BookingStatus Status { get; set; }

    public int Count { get; set; }
}
