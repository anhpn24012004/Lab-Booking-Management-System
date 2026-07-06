using RoomBooking.API.Application.Services.Interfaces;

namespace RoomBooking.API.Application.Services;

public class NotificationGrpcClient : INotificationGrpcClient
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<NotificationGrpcClient> _logger;

    public NotificationGrpcClient(IConfiguration configuration, ILogger<NotificationGrpcClient> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task SendNotificationAsync(string userId, string message)
    {
        var endpoint = _configuration["NotificationGrpc:Endpoint"] ?? "mock://RoomBooking.NotificationGrpc";

        _logger.LogInformation(
            "Mock gRPC SendNotification called. Endpoint: {Endpoint}, UserId: {UserId}, Message: {Message}",
            endpoint,
            userId,
            message);

        return Task.CompletedTask;
    }
}
