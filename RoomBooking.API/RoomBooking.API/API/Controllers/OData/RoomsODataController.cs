using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Application.DTOs.Rooms;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Controllers.OData;

[Authorize(Policy = "UserStaffAdmin")]
[Route("odata/rooms")]
[Produces("application/json", "application/xml")]
public class RoomsODataController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public RoomsODataController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    [EnableQuery(MaxTop = 100)]
    public IQueryable<RoomResponseDto> Get()
    {
        return _unitOfWork.Rooms.Query()
            .Include(x => x.RoomType)
            .Select(x => new RoomResponseDto
            {
                RoomId = x.RoomId,
                RoomName = x.RoomName,
                Location = x.Location,
                Capacity = x.Capacity,
                Status = x.Status,
                RoomTypeId = x.RoomTypeId,
                RoomTypeName = x.RoomType.TypeName
            });
    }
}
