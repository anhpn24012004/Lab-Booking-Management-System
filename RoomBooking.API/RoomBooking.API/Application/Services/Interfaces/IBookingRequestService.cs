using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.BookingRequests;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IBookingRequestService
{
    Task<Result<BookingRequestResponseDto>> CreateAsync(CreateBookingRequestDto request, string userId);

    Task<Result<List<BookingRequestResponseDto>>> GetMyAsync(string userId);

    Task<Result<List<BookingRequestResponseDto>>> GetAllAsync();

    Task<Result<BookingRequestResponseDto>> GetByIdAsync(int id, string userId, bool canViewAll);

    Task<Result<BookingRequestResponseDto>> ApproveAsync(int id, string approverUserId);

    Task<Result<BookingRequestResponseDto>> RejectAsync(int id, RejectBookingRequestDto request, string approverUserId);

    Task<Result<BookingRequestResponseDto>> CancelAsync(int id, string userId);

    Task<Result<BookingRequestResponseDto>> CompleteAsync(int id, string approverUserId);
}
