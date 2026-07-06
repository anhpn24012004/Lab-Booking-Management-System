using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Application.DTOs.Rooms;

public class RoomResponseDto
{
    public int RoomId { get; set; }

    public string RoomName { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public RoomStatus Status { get; set; }

    public int RoomTypeId { get; set; }

    public string RoomTypeName { get; set; } = string.Empty;
}
