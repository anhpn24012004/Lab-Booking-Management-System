using RoomBooking.MVC.Models;
using RoomBooking.MVC.Models.Rooms;

namespace RoomBooking.MVC.Services;

public class RoomApiService
{
    private readonly ApiClient _apiClient;

    public RoomApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<PagedResult<RoomViewModel>>> GetRoomsAsync(string? search, int? status, int? typeId)
    {
        var query = new List<string> { "pageNumber=1", "pageSize=100" };

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search)}");
        }

        if (status.HasValue)
        {
            query.Add($"status={status.Value}");
        }

        if (typeId.HasValue)
        {
            query.Add($"typeId={typeId.Value}");
        }

        return _apiClient.GetAsync<PagedResult<RoomViewModel>>($"api/rooms?{string.Join("&", query)}");
    }

    public Task<ApiResult<RoomViewModel>> GetByIdAsync(int id)
    {
        return _apiClient.GetAsync<RoomViewModel>($"api/rooms/{id}");
    }

    public Task<ApiResult<RoomViewModel>> CreateAsync(RoomViewModel request)
    {
        return _apiClient.PostAsync<RoomViewModel>("api/rooms", request);
    }

    public Task<ApiResult<RoomViewModel>> UpdateAsync(int id, RoomViewModel request)
    {
        return _apiClient.PutAsync<RoomViewModel>($"api/rooms/{id}", request);
    }

    public Task<ApiResult<object>> DeleteAsync(int id)
    {
        return _apiClient.DeleteAsync<object>($"api/rooms/{id}");
    }
}
