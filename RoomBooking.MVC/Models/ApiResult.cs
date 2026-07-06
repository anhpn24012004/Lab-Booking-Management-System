namespace RoomBooking.MVC.Models;

public class ApiResult<T>
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }

    public T? Data { get; set; }
}
