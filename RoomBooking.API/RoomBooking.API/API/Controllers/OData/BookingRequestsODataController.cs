using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.DTOs.BookingRequests;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Controllers.OData;

[Authorize(Policy = "StaffOrAdmin")]
[Route("odata/booking-requests")]
[Produces("application/json", "application/xml")]
public class BookingRequestsODataController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public BookingRequestsODataController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [EnableQuery(MaxTop = 100)]
    public IQueryable<BookingRequestResponseDto> Get()
    {
        return _unitOfWork.BookingRequests.Query()
            .Include(x => x.User)
            .Include(x => x.ApprovedByUser)
            .Include(x => x.Room)
            .Select(x => new BookingRequestResponseDto
            {
                BookingRequestId = x.BookingRequestId,
                UserId = x.UserId,
                UserFullName = x.User.FullName,
                RoomId = x.RoomId,
                RoomName = x.Room.RoomName,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                ParticipantCount = x.ParticipantCount,
                Purpose = x.Purpose,
                Status = x.Status,
                RejectReason = x.RejectReason,
                ApprovedByUserId = x.ApprovedByUserId,
                ApprovedByFullName = x.ApprovedByUser == null ? null : x.ApprovedByUser.FullName,
                ApprovedAt = x.ApprovedAt,
                CreatedAt = x.CreatedAt
            });
    }
}
