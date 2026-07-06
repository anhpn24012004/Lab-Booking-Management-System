using RoomBooking.MVC.Models;
using RoomBooking.MVC.Models.BookingRequests;

namespace RoomBooking.MVC.Services;

public class BookingRequestApiService
{
    private readonly ApiClient _apiClient;

    public BookingRequestApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<ApiResult<BookingRequestViewModel>> CreateAsync(CreateBookingRequestViewModel request)
    {
        return _apiClient.PostAsync<BookingRequestViewModel>("api/booking-requests", request);
    }

    public Task<ApiResult<List<BookingRequestViewModel>>> GetMyAsync()
    {
        return _apiClient.GetAsync<List<BookingRequestViewModel>>("api/booking-requests/my");
    }

    public Task<ApiResult<List<BookingRequestViewModel>>> GetAllAsync()
    {
        return _apiClient.GetAsync<List<BookingRequestViewModel>>("api/booking-requests");
    }

    public Task<ApiResult<BookingRequestViewModel>> GetByIdAsync(int id)
    {
        return _apiClient.GetAsync<BookingRequestViewModel>($"api/booking-requests/{id}");
    }

    public Task<ApiResult<BookingRequestViewModel>> ApproveAsync(int id)
    {
        return _apiClient.PutAsync<BookingRequestViewModel>($"api/booking-requests/{id}/approve");
    }

    public Task<ApiResult<BookingRequestViewModel>> RejectAsync(int id, RejectBookingRequestViewModel request)
    {
        return _apiClient.PutAsync<BookingRequestViewModel>($"api/booking-requests/{id}/reject", request);
    }

    public Task<ApiResult<BookingRequestViewModel>> CancelAsync(int id)
    {
        return _apiClient.PutAsync<BookingRequestViewModel>($"api/booking-requests/{id}/cancel");
    }

    public Task<ApiResult<BookingRequestViewModel>> CompleteAsync(int id)
    {
        return _apiClient.PutAsync<BookingRequestViewModel>($"api/booking-requests/{id}/complete");
    }
}
