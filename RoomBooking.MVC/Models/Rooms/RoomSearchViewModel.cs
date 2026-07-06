namespace RoomBooking.MVC.Models.Rooms;

public class RoomSearchViewModel
{
    public string? Search { get; set; }

    public int? Status { get; set; }

    public int? TypeId { get; set; }

    public List<RoomViewModel> Rooms { get; set; } = new();
}
