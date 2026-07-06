namespace RoomBooking.API.Application.Services.Interfaces;

public interface INotificationGrpcClient
{
    Task SendNotificationAsync(string userId, string message);
}
