using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Infrastructure.Data;
using RoomBooking.API.Infrastructure.Repositories.Interfaces;

namespace RoomBooking.API.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        RoomTypes = new GenericRepository<RoomType>(_context);
        Rooms = new GenericRepository<Room>(_context);
        Equipments = new GenericRepository<Equipment>(_context);
        RoomEquipments = new GenericRepository<RoomEquipment>(_context);
        BookingRequests = new GenericRepository<BookingRequest>(_context);
        MaintenanceSchedules = new GenericRepository<MaintenanceSchedule>(_context);
        Notifications = new GenericRepository<Notification>(_context);
    }

    public IGenericRepository<RoomType> RoomTypes { get; }

    public IGenericRepository<Room> Rooms { get; }

    public IGenericRepository<Equipment> Equipments { get; }

    public IGenericRepository<RoomEquipment> RoomEquipments { get; }

    public IGenericRepository<BookingRequest> BookingRequests { get; }

    public IGenericRepository<MaintenanceSchedule> MaintenanceSchedules { get; }

    public IGenericRepository<Notification> Notifications { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}