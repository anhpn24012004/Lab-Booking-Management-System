using System.ComponentModel.DataAnnotations;

namespace RoomBooking.MVC.Models.Rooms;

public class RoomViewModel
{
    public int RoomId { get; set; }

    [Required]
    [MaxLength(100)]
    public string RoomName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Location { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public int Status { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    public string RoomTypeName { get; set; } = string.Empty;
}
