using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Domain.Enum;

namespace RoomBooking.API.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Equipment> Equipments => Set<Equipment>();
        public DbSet<RoomEquipment> RoomEquipments => Set<RoomEquipment>();
        public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();
        public DbSet<MaintenanceSchedule> MaintenanceSchedules => Set<MaintenanceSchedule>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MaintenanceSchedule>()
    .HasKey(x => x.MaintenanceId);

            builder.Entity<RoomType>()
                .HasKey(x => x.RoomTypeId);

            builder.Entity<Room>()
                .HasKey(x => x.RoomId);

            builder.Entity<Equipment>()
                .HasKey(x => x.EquipmentId);

            builder.Entity<BookingRequest>()
                .HasKey(x => x.BookingRequestId);

            builder.Entity<Notification>()
                .HasKey(x => x.NotificationId);

            builder.Entity<Room>()
                .Property(x => x.Status)
                .HasConversion<string>();

            builder.Entity<BookingRequest>()
                .Property(x => x.Status)
                .HasConversion<string>();

            builder.Entity<RoomEquipment>()
                .HasKey(x => new { x.RoomId, x.EquipmentId });

            builder.Entity<RoomEquipment>()
                .HasOne(x => x.Room)
                .WithMany(x => x.RoomEquipments)
                .HasForeignKey(x => x.RoomId);

            builder.Entity<RoomEquipment>()
                .HasOne(x => x.Equipment)
                .WithMany(x => x.RoomEquipments)
                .HasForeignKey(x => x.EquipmentId);

            builder.Entity<BookingRequest>()
                .HasOne(x => x.User)
                .WithMany(x => x.BookingRequests)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BookingRequest>()
                .HasOne(x => x.ApprovedByUser)
                .WithMany(x => x.ApprovedBookingRequests)
                .HasForeignKey(x => x.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RoomType>().HasData(
                new RoomType
                {
                    RoomTypeId = 1,
                    TypeName = "Lecture Room",
                    Description = "Normal classroom for lectures"
                },
                new RoomType
                {
                    RoomTypeId = 2,
                    TypeName = "Computer Lab",
                    Description = "Room with computers for practice sessions"
                },
                new RoomType
                {
                    RoomTypeId = 3,
                    TypeName = "Meeting Room",
                    Description = "Room for meetings and discussions"
                }
            );

            builder.Entity<Equipment>().HasData(
                new Equipment
                {
                    EquipmentId = 1,
                    EquipmentName = "Projector",
                    Description = "Presentation device"
                },
                new Equipment
                {
                    EquipmentId = 2,
                    EquipmentName = "Whiteboard",
                    Description = "Teaching board"
                },
                new Equipment
                {
                    EquipmentId = 3,
                    EquipmentName = "Computer",
                    Description = "Desktop computer"
                },
                new Equipment
                {
                    EquipmentId = 4,
                    EquipmentName = "Microphone",
                    Description = "Audio device"
                },
                new Equipment
                {
                    EquipmentId = 5,
                    EquipmentName = "Speaker",
                    Description = "Sound system"
                }
            );

            builder.Entity<Room>().HasData(
                new Room
                {
                    RoomId = 1,
                    RoomName = "A101",
                    Location = "Building A - Floor 1",
                    Capacity = 40,
                    Status = RoomStatus.Available,
                    RoomTypeId = 1
                },
                new Room
                {
                    RoomId = 2,
                    RoomName = "A102",
                    Location = "Building A - Floor 1",
                    Capacity = 45,
                    Status = RoomStatus.Available,
                    RoomTypeId = 1
                },
                new Room
                {
                    RoomId = 3,
                    RoomName = "LAB201",
                    Location = "Building B - Floor 2",
                    Capacity = 35,
                    Status = RoomStatus.Available,
                    RoomTypeId = 2
                },
                new Room
                {
                    RoomId = 4,
                    RoomName = "LAB202",
                    Location = "Building B - Floor 2",
                    Capacity = 30,
                    Status = RoomStatus.Maintenance,
                    RoomTypeId = 2
                },
                new Room
                {
                    RoomId = 5,
                    RoomName = "M301",
                    Location = "Building C - Floor 3",
                    Capacity = 20,
                    Status = RoomStatus.Available,
                    RoomTypeId = 3
                }
            );

            builder.Entity<RoomEquipment>().HasData(
                new RoomEquipment { RoomId = 1, EquipmentId = 1, Quantity = 1 },
                new RoomEquipment { RoomId = 1, EquipmentId = 2, Quantity = 1 },
                new RoomEquipment { RoomId = 2, EquipmentId = 1, Quantity = 1 },
                new RoomEquipment { RoomId = 2, EquipmentId = 2, Quantity = 1 },
                new RoomEquipment { RoomId = 3, EquipmentId = 3, Quantity = 35 },
                new RoomEquipment { RoomId = 3, EquipmentId = 1, Quantity = 1 },
                new RoomEquipment { RoomId = 4, EquipmentId = 3, Quantity = 30 },
                new RoomEquipment { RoomId = 5, EquipmentId = 4, Quantity = 2 },
                new RoomEquipment { RoomId = 5, EquipmentId = 5, Quantity = 2 }
            );

            builder.Entity<MaintenanceSchedule>().HasData(
                new MaintenanceSchedule
                {
                    MaintenanceId = 1,
                    RoomId = 4,
                    StartTime = new DateTime(2026, 7, 8, 8, 0, 0),
                    EndTime = new DateTime(2026, 7, 9, 17, 0, 0),
                    Reason = "Computer maintenance",
                    CreatedAt = new DateTime(2026, 7, 1, 8, 0, 0)
                }
            );
        }
    }
}
