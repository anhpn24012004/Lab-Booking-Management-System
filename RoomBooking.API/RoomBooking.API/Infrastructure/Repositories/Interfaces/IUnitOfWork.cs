using RoomBooking.API.Domain.Entities;

namespace RoomBooking.API.Infrastructure.Repositories.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<RoomType> RoomTypes { get; }

    IGenericRepository<Room> Rooms { get; }

    IGenericRepository<Equipment> Equipments { get; }

    IGenericRepository<RoomEquipment> RoomEquipments { get; }

    IGenericRepository<BookingRequest> BookingRequests { get; }

    IGenericRepository<MaintenanceSchedule> MaintenanceSchedules { get; }

    IGenericRepository<Notification> Notifications { get; }

    Task<int> SaveChangesAsync();
}