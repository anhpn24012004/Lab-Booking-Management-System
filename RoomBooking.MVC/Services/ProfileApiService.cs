using RoomBooking.MVC.Models;
using RoomBooking.MVC.Models.Profile;

namespace RoomBooking.MVC.Services;

public class ProfileApiService
{
    private readonly ApiClient _apiClient;

    public ProfileApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<ProfileViewModel>> GetMyProfileAsync()
    {
        return _apiClient.GetAsync<ProfileViewModel>("api/profile/my");
    }

    public Task<ApiResult<ProfileViewModel>> UpdateMyProfileAsync(ProfileViewModel request)
    {
        return _apiClient.PutAsync<ProfileViewModel>("api/profile/my", new
        {
            request.FullName,
            request.DateOfBirth,
            request.PhoneNumber,
            request.Address
        });
    }

    public Task<ApiResult<object>> ChangePasswordAsync(ChangePasswordViewModel request)
    {
        return _apiClient.PutAsync<object>("api/profile/my/password", new
        {
            request.CurrentPassword,
            request.NewPassword
        });
    }
}
