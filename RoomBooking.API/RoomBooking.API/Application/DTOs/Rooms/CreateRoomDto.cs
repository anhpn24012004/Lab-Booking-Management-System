using System.ComponentModel.DataAnnotations;
using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Application.DTOs.Rooms;

public class CreateRoomDto
{
    [Required]
    [MaxLength(100)]
    public string RoomName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Location { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public RoomStatus Status { get; set; } = RoomStatus.Available;

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }
}
