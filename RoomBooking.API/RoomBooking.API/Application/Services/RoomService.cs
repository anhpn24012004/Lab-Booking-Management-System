using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.Common;
using RoomBooking.API.Application.DTOs.Rooms;
using RoomBooking.API.Application.Services.Interfaces;
using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Domain.Enum;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Application.Services;

public class RoomService : IRoomService
{
    private readonly IUnitOfWork _unitOfWork;

    public RoomService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedResult<RoomResponseDto>>> GetRoomsAsync(
        int pageNumber,
        int pageSize,
        string? search,
        RoomStatus? status,
        int? typeId)
    {
        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);

        var query = _unitOfWork.Rooms.Query().Include(x => x.RoomType).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.RoomName.Contains(keyword) || x.Location.Contains(keyword));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (typeId.HasValue)
        {
            query = query.Where(x => x.RoomTypeId == typeId.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.RoomName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToResponse(x))
            .ToListAsync();

        return Result<PagedResult<RoomResponseDto>>.Success(new PagedResult<RoomResponseDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<RoomResponseDto>> GetByIdAsync(int id)
    {
        var room = await _unitOfWork.Rooms.Query()
            .Include(x => x.RoomType)
            .FirstOrDefaultAsync(x => x.RoomId == id);

        if (room == null)
        {
            return Result<RoomResponseDto>.Failure("Room not found.", StatusCodes.Status404NotFound);
        }

        return Result<RoomResponseDto>.Success(ToResponse(room));
    }

    public async Task<Result<RoomResponseDto>> CreateAsync(CreateRoomDto request)
    {
        var roomTypeExists = await _unitOfWork.RoomTypes.Query()
            .AnyAsync(x => x.RoomTypeId == request.RoomTypeId);

        if (!roomTypeExists)
        {
            return Result<RoomResponseDto>.Failure("Room type not found.", StatusCodes.Status400BadRequest);
        }

        var room = new Room
        {
            RoomName = request.RoomName.Trim(),
            Location = request.Location.Trim(),
            Capacity = request.Capacity,
            Status = request.Status,
            RoomTypeId = request.RoomTypeId
        };

        await _unitOfWork.Rooms.AddAsync(room);
        await _unitOfWork.SaveChangesAsync();

        return await GetCreatedRoomAsync(room.RoomId);
    }

    public async Task<Result<RoomResponseDto>> UpdateAsync(int id, UpdateRoomDto request)
    {
        var room = await _unitOfWork.Rooms.GetByIdAsync(id);
        if (room == null)
        {
            return Result<RoomResponseDto>.Failure("Room not found.", StatusCodes.Status404NotFound);
        }

        var roomTypeExists = await _unitOfWork.RoomTypes.Query()
            .AnyAsync(x => x.RoomTypeId == request.RoomTypeId);

        if (!roomTypeExists)
        {
            return Result<RoomResponseDto>.Failure("Room type not found.", StatusCodes.Status400BadRequest);
        }

        room.RoomName = request.RoomName.Trim();
        room.Location = request.Location.Trim();
        room.Capacity = request.Capacity;
        room.Status = request.Status;
        room.RoomTypeId = request.RoomTypeId;

        _unitOfWork.Rooms.Update(room);
        await _unitOfWork.SaveChangesAsync();

        return await GetCreatedRoomAsync(room.RoomId);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var room = await _unitOfWork.Rooms.GetByIdAsync(id);
        if (room == null)
        {
            return Result.Failure("Room not found.", StatusCodes.Status404NotFound);
        }

        var hasBookings = await _unitOfWork.BookingRequests.Query().AnyAsync(x => x.RoomId == id);
        if (hasBookings)
        {
            return Result.Failure("Cannot delete room because it has booking requests.", StatusCodes.Status409Conflict);
        }

        _unitOfWork.Rooms.Delete(room);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Room deleted successfully.");
    }

    private async Task<Result<RoomResponseDto>> GetCreatedRoomAsync(int roomId)
    {
        var room = await _unitOfWork.Rooms.Query()
            .Include(x => x.RoomType)
            .FirstAsync(x => x.RoomId == roomId);

        return Result<RoomResponseDto>.Success(ToResponse(room), statusCode: StatusCodes.Status200OK);
    }

    private static RoomResponseDto ToResponse(Room room)
    {
        return new RoomResponseDto
        {
            RoomId = room.RoomId,
            RoomName = room.RoomName,
            Location = room.Location,
            Capacity = room.Capacity,
            Status = room.Status,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType?.TypeName ?? string.Empty
        };
    }
}
