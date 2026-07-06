using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Rooms;
using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Application.Services.Interfaces;

public interface IRoomService
{
    Task<Result<PagedResult<RoomResponseDto>>> GetRoomsAsync(
        int pageNumber,
        int pageSize,
        string? search,
        RoomStatus? status,
        int? typeId);

    Task<Result<RoomResponseDto>> GetByIdAsync(int id);

    Task<Result<RoomResponseDto>> CreateAsync(CreateRoomDto request);

    Task<Result<RoomResponseDto>> UpdateAsync(int id, UpdateRoomDto request);

    Task<Result> DeleteAsync(int id);
}
