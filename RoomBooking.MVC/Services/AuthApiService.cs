using RoomBooking.MVC.Models;
using RoomBooking.MVC.Models.Auth;

namespace RoomBooking.MVC.Services;

public class AuthApiService
{
    private readonly ApiClient _apiClient;

    public AuthApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<AuthResponseViewModel>> LoginAsync(LoginRequestViewModel request)
    {
        return _apiClient.PostAsync<AuthResponseViewModel>("api/auth/login", request);
    }

    public Task<ApiResult<AuthResponseViewModel>> RegisterAsync(RegisterRequestViewModel request)
    {
        return _apiClient.PostAsync<AuthResponseViewModel>("api/auth/register", request);
    }
}
