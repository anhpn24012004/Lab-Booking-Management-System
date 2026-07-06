using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.BookingRequests;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Domain.Enum;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Application.Services;

public class BookingRequestService : IBookingRequestService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationGrpcClient _notificationGrpcClient;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingRequestService(
        IUnitOfWork unitOfWork,
        INotificationGrpcClient notificationGrpcClient,
        UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _notificationGrpcClient = notificationGrpcClient;
        _userManager = userManager;
    }

    public async Task<Result<BookingRequestResponseDto>> CreateAsync(CreateBookingRequestDto request, string userId)
    {
        var validation = await ValidateCreateAsync(request);
        if (!validation.IsSuccess)
        {
            return Result<BookingRequestResponseDto>.Failure(validation.Message!, validation.StatusCode);
        }

        var booking = new BookingRequest
        {
            UserId = userId,
            RoomId = request.RoomId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            ParticipantCount = request.ParticipantCount,
            Purpose = request.Purpose.Trim(),
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.BookingRequests.AddAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = userId,
            Message = $"Booking #{booking.BookingRequestId} has been created and is pending approval.",
            RelatedBookingRequestId = booking.BookingRequestId,
            CreatedAt = DateTime.UtcNow
        });
        await AddStaffAdminNotificationsAsync(booking, userId);

        await _unitOfWork.SaveChangesAsync();

        return Result<BookingRequestResponseDto>.Success(
            await GetResponseByIdAsync(booking.BookingRequestId),
            "Booking request created successfully.",
            StatusCodes.Status201Created);
    }

    public async Task<Result<List<BookingRequestResponseDto>>> GetMyAsync(string userId)
    {
        var items = await BaseQuery()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => ToResponse(x))
            .ToListAsync();

        return Result<List<BookingRequestResponseDto>>.Success(items);
    }

    public async Task<Result<List<BookingRequestResponseDto>>> GetAllAsync()
    {
        var items = await BaseQuery()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => ToResponse(x))
            .ToListAsync();

        return Result<List<BookingRequestResponseDto>>.Success(items);
    }

    public async Task<Result<BookingRequestResponseDto>> GetByIdAsync(int id, string userId, bool canViewAll)
    {
        var booking = await BaseQuery().FirstOrDefaultAsync(x => x.BookingRequestId == id);
        if (booking == null)
        {
            return Result<BookingRequestResponseDto>.Failure("Booking request not found.", StatusCodes.Status404NotFound);
        }

        if (!canViewAll && booking.UserId != userId)
        {
            return Result<BookingRequestResponseDto>.Failure("You are not allowed to view this booking request.", StatusCodes.Status403Forbidden);
        }

        return Result<BookingRequestResponseDto>.Success(ToResponse(booking));
    }

    public async Task<Result<BookingRequestResponseDto>> ApproveAsync(int id, string approverUserId)
    {
        var booking = await GetTrackedBookingAsync(id);
        if (booking == null)
        {
            return Result<BookingRequestResponseDto>.Failure("Booking request not found.", StatusCodes.Status404NotFound);
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result<BookingRequestResponseDto>.Failure("Only pending booking requests can be approved.", StatusCodes.Status400BadRequest);
        }

        var hasConflict = await HasScheduleConflictAsync(booking.RoomId, booking.StartTime, booking.EndTime, booking.BookingRequestId);
        if (hasConflict)
        {
            return Result<BookingRequestResponseDto>.Failure("This booking request conflicts with another booking or maintenance schedule.", StatusCodes.Status409Conflict);
        }

        booking.Status = BookingStatus.Approved;
        booking.ApprovedByUserId = approverUserId;
        booking.ApprovedAt = DateTime.UtcNow;
        booking.RejectReason = null;

        await AddNotificationAsync(booking.UserId, $"Booking #{booking.BookingRequestId} has been approved.", booking.BookingRequestId, sendGrpc: true);
        await _unitOfWork.SaveChangesAsync();

        return Result<BookingRequestResponseDto>.Success(await GetResponseByIdAsync(id), "Booking request approved successfully.");
    }

    public async Task<Result<BookingRequestResponseDto>> RejectAsync(int id, RejectBookingRequestDto request, string approverUserId)
    {
        var booking = await GetTrackedBookingAsync(id);
        if (booking == null)
        {
            return Result<BookingRequestResponseDto>.Failure("Booking request not found.", StatusCodes.Status404NotFound);
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return Result<BookingRequestResponseDto>.Failure("Only pending booking requests can be rejected.", StatusCodes.Status400BadRequest);
        }

        booking.Status = BookingStatus.Rejected;
        booking.RejectReason = request.Reason.Trim();
        booking.ApprovedByUserId = approverUserId;
        booking.ApprovedAt = DateTime.UtcNow;

        await AddNotificationAsync(booking.UserId, $"Booking #{booking.BookingRequestId} has been rejected. Reason: {booking.RejectReason}", booking.BookingRequestId, sendGrpc: true);
        await _unitOfWork.SaveChangesAsync();

        return Result<BookingRequestResponseDto>.Success(await GetResponseByIdAsync(id), "Booking request rejected successfully.");
    }

    public async Task<Result<BookingRequestResponseDto>> CancelAsync(int id, string userId)
    {
        var booking = await GetTrackedBookingAsync(id);
        if (booking == null)
        {
            return Result<BookingRequestResponseDto>.Failure("Booking request not found.", StatusCodes.Status404NotFound);
        }

        if (booking.UserId != userId)
        {
            return Result<BookingRequestResponseDto>.Failure("You can only cancel your own booking request.", StatusCodes.Status403Forbidden);
        }

        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Approved)
        {
            return Result<BookingRequestResponseDto>.Failure("Only pending or approved booking requests can be cancelled.", StatusCodes.Status400BadRequest);
        }

        if (booking.StartTime <= DateTime.UtcNow)
        {
            return Result<BookingRequestResponseDto>.Failure("Cannot cancel a booking request after its start time.", StatusCodes.Status400BadRequest);
        }

        booking.Status = BookingStatus.Cancelled;

        await AddNotificationAsync(booking.UserId, $"Booking #{booking.BookingRequestId} has been cancelled.", booking.BookingRequestId, sendGrpc: true);
        await _unitOfWork.SaveChangesAsync();

        return Result<BookingRequestResponseDto>.Success(await GetResponseByIdAsync(id), "Booking request cancelled successfully.");
    }

    public async Task<Result<BookingRequestResponseDto>> CompleteAsync(int id, string approverUserId)
    {
        var booking = await GetTrackedBookingAsync(id);
        if (booking == null)
        {
            return Result<BookingRequestResponseDto>.Failure("Booking request not found.", StatusCodes.Status404NotFound);
        }

        if (booking.Status != BookingStatus.Approved)
        {
            return Result<BookingRequestResponseDto>.Failure("Only approved booking requests can be completed.", StatusCodes.Status400BadRequest);
        }

        booking.Status = BookingStatus.Completed;
        booking.ApprovedByUserId = approverUserId;
        booking.ApprovedAt = DateTime.UtcNow;

        await AddNotificationAsync(booking.UserId, $"Booking #{booking.BookingRequestId} has been completed.", booking.BookingRequestId, sendGrpc: true);
        await _unitOfWork.SaveChangesAsync();

        return Result<BookingRequestResponseDto>.Success(await GetResponseByIdAsync(id), "Booking request completed successfully.");
    }

    private async Task<Result> ValidateCreateAsync(CreateBookingRequestDto request)
    {
        if (request.StartTime >= request.EndTime)
        {
            return Result.Failure("StartTime must be earlier than EndTime.", StatusCodes.Status400BadRequest);
        }

        if (request.StartTime <= DateTime.UtcNow)
        {
            return Result.Failure("StartTime cannot be in the past.", StatusCodes.Status400BadRequest);
        }

        if (request.ParticipantCount <= 0)
        {
            return Result.Failure("ParticipantCount must be greater than 0.", StatusCodes.Status400BadRequest);
        }

        if (string.IsNullOrWhiteSpace(request.Purpose))
        {
            return Result.Failure("Purpose is required.", StatusCodes.Status400BadRequest);
        }

        var room = await _unitOfWork.Rooms.GetByIdAsync(request.RoomId);
        if (room == null)
        {
            return Result.Failure("Room not found.", StatusCodes.Status404NotFound);
        }

        if (room.Status != RoomStatus.Available)
        {
            return Result.Failure("Only available rooms can be booked.", StatusCodes.Status400BadRequest);
        }

        if (request.ParticipantCount > room.Capacity)
        {
            return Result.Failure("Participant count cannot exceed room capacity.", StatusCodes.Status400BadRequest);
        }

        if (await HasScheduleConflictAsync(request.RoomId, request.StartTime, request.EndTime))
        {
            return Result.Failure("This room is unavailable during the selected time.", StatusCodes.Status409Conflict);
        }

        return Result.Success();
    }

    private async Task<bool> HasScheduleConflictAsync(int roomId, DateTime startTime, DateTime endTime, int? ignoreBookingId = null)
    {
        var hasBookingConflict = await _unitOfWork.BookingRequests.Query()
            .AnyAsync(x =>
                x.RoomId == roomId &&
                (!ignoreBookingId.HasValue || x.BookingRequestId != ignoreBookingId.Value) &&
                (x.Status == BookingStatus.Approved || x.Status == BookingStatus.Pending) &&
                startTime < x.EndTime &&
                endTime > x.StartTime);

        if (hasBookingConflict)
        {
            return true;
        }

        return await _unitOfWork.MaintenanceSchedules.Query()
            .AnyAsync(x =>
                x.RoomId == roomId &&
                startTime < x.EndTime &&
                endTime > x.StartTime);
    }

    private IQueryable<BookingRequest> BaseQuery()
    {
        return _unitOfWork.BookingRequests.Query()
            .Include(x => x.User)
            .Include(x => x.ApprovedByUser)
            .Include(x => x.Room);
    }

    private async Task<BookingRequest?> GetTrackedBookingAsync(int id)
    {
        return await _unitOfWork.BookingRequests.Query()
            .FirstOrDefaultAsync(x => x.BookingRequestId == id);
    }

    private async Task<BookingRequestResponseDto> GetResponseByIdAsync(int id)
    {
        var booking = await BaseQuery().FirstAsync(x => x.BookingRequestId == id);
        return ToResponse(booking);
    }

    private async Task AddNotificationAsync(string userId, string message, int? relatedBookingRequestId = null, bool sendGrpc = false)
    {
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = userId,
            Message = message,
            RelatedBookingRequestId = relatedBookingRequestId,
            CreatedAt = DateTime.UtcNow
        });

        if (sendGrpc)
        {
            await _notificationGrpcClient.SendNotificationAsync(userId, message);
        }
    }

    private async Task AddStaffAdminNotificationsAsync(BookingRequest booking, string requesterUserId)
    {
        var requester = await _userManager.FindByIdAsync(requesterUserId);
        var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
        var recipients = new List<ApplicationUser>();

        recipients.AddRange(await _userManager.GetUsersInRoleAsync("Staff"));
        recipients.AddRange(await _userManager.GetUsersInRoleAsync("Admin"));

        var message =
            $"Booking #{booking.BookingRequestId} waiting for approval: {requester?.FullName ?? "a user"} booked " +
            $"{room?.RoomName ?? booking.RoomId.ToString()} at {room?.Location ?? "unknown location"} " +
            $"from {booking.StartTime:g} to {booking.EndTime:g}.";

        foreach (var recipient in recipients.DistinctBy(x => x.Id))
        {
            await AddNotificationAsync(recipient.Id, message, booking.BookingRequestId);
        }
    }

    private static BookingRequestResponseDto ToResponse(BookingRequest booking)
    {
        return new BookingRequestResponseDto
        {
            BookingRequestId = booking.BookingRequestId,
            UserId = booking.UserId,
            UserFullName = booking.User?.FullName ?? string.Empty,
            RoomId = booking.RoomId,
            RoomName = booking.Room?.RoomName ?? string.Empty,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            ParticipantCount = booking.ParticipantCount,
            Purpose = booking.Purpose,
            Status = booking.Status,
            RejectReason = booking.RejectReason,
            ApprovedByUserId = booking.ApprovedByUserId,
            ApprovedByFullName = booking.ApprovedByUser?.FullName,
            ApprovedAt = booking.ApprovedAt,
            CreatedAt = booking.CreatedAt
        };
    }
}
