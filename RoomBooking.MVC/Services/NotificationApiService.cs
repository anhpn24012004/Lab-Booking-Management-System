using RoomBooking.MVC.Models;
using RoomBooking.MVC.Models.Notifications;

namespace RoomBooking.MVC.Services;

public class NotificationApiService
{
    private readonly ApiClient _apiClient;

    public NotificationApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<List<NotificationViewModel>>> GetMyAsync()
    {
        return _apiClient.GetAsync<List<NotificationViewModel>>("api/notifications/my");
    }

    public Task<ApiResult<NotificationViewModel>> MarkAsReadAsync(int id)
    {
        return _apiClient.PutAsync<NotificationViewModel>($"api/notifications/{id}/read");
    }
}
