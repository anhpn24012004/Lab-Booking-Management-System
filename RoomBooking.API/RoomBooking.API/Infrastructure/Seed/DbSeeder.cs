using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoomBooking.API.Domain.Entities;
using RoomBooking.API.Domain.Enum;
using RoomBooking.API.Infrastructure.Data;

namespace RoomBooking.API.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        AppDbContext dbContext)
    {
        string[] roles = { "Admin", "Staff", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await CreateUserAsync(userManager, "admin@room.com", "Admin@123", "System Admin", "Admin");
        await CreateUserAsync(userManager, "staff@room.com", "Staff@123", "Booking Staff", "Staff");
        await CreateUserAsync(userManager, "user@room.com", "User@123", "Normal User", "User");
        await SeedBookingRequestsAsync(userManager, dbContext);
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser != null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    private static async Task SeedBookingRequestsAsync(UserManager<ApplicationUser> userManager, AppDbContext dbContext)
    {
        var user = await userManager.FindByEmailAsync("user@room.com");
        var staff = await userManager.FindByEmailAsync("staff@room.com");
        var admin = await userManager.FindByEmailAsync("admin@room.com");

        if (user == null || staff == null || admin == null)
        {
            return;
        }

        var sampleBookings = new List<BookingRequest>
        {
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 1,
                StartTime = new DateTime(2026, 7, 10, 8, 0, 0),
                EndTime = new DateTime(2026, 7, 10, 10, 0, 0),
                ParticipantCount = 30,
                Purpose = "Project discussion",
                Status = BookingStatus.Pending,
                CreatedAt = new DateTime(2026, 7, 6, 8, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 2,
                StartTime = new DateTime(2026, 7, 10, 13, 0, 0),
                EndTime = new DateTime(2026, 7, 10, 15, 0, 0),
                ParticipantCount = 35,
                Purpose = "Group presentation",
                Status = BookingStatus.Approved,
                ApprovedByUserId = staff.Id,
                ApprovedAt = new DateTime(2026, 7, 6, 9, 0, 0),
                CreatedAt = new DateTime(2026, 7, 5, 8, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 3,
                StartTime = new DateTime(2026, 7, 11, 8, 0, 0),
                EndTime = new DateTime(2026, 7, 11, 10, 0, 0),
                ParticipantCount = 20,
                Purpose = "Lab practice",
                Status = BookingStatus.Rejected,
                RejectReason = "Room is reserved for faculty work.",
                ApprovedByUserId = staff.Id,
                ApprovedAt = new DateTime(2026, 7, 6, 10, 0, 0),
                CreatedAt = new DateTime(2026, 7, 5, 9, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 5,
                StartTime = new DateTime(2026, 7, 12, 8, 0, 0),
                EndTime = new DateTime(2026, 7, 12, 9, 30, 0),
                ParticipantCount = 12,
                Purpose = "Team meeting",
                Status = BookingStatus.Cancelled,
                CreatedAt = new DateTime(2026, 7, 5, 10, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 1,
                StartTime = new DateTime(2026, 7, 3, 8, 0, 0),
                EndTime = new DateTime(2026, 7, 3, 10, 0, 0),
                ParticipantCount = 25,
                Purpose = "Completed class session",
                Status = BookingStatus.Completed,
                ApprovedByUserId = staff.Id,
                ApprovedAt = new DateTime(2026, 7, 3, 10, 30, 0),
                CreatedAt = new DateTime(2026, 7, 2, 8, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 5,
                StartTime = new DateTime(2026, 7, 13, 9, 0, 0),
                EndTime = new DateTime(2026, 7, 13, 11, 0, 0),
                ParticipantCount = 15,
                Purpose = "Workshop planning",
                Status = BookingStatus.Pending,
                CreatedAt = new DateTime(2026, 7, 6, 11, 0, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 3,
                StartTime = new DateTime(2026, 7, 14, 13, 0, 0),
                EndTime = new DateTime(2026, 7, 14, 16, 0, 0),
                ParticipantCount = 30,
                Purpose = "Approved lab training",
                Status = BookingStatus.Approved,
                ApprovedByUserId = staff.Id,
                ApprovedAt = new DateTime(2026, 7, 6, 11, 30, 0),
                CreatedAt = new DateTime(2026, 7, 6, 10, 30, 0)
            },
            new BookingRequest
            {
                UserId = user.Id,
                RoomId = 2,
                StartTime = new DateTime(2026, 7, 15, 8, 0, 0),
                EndTime = new DateTime(2026, 7, 15, 9, 30, 0),
                ParticipantCount = 18,
                Purpose = "Rejected consultation session",
                Status = BookingStatus.Rejected,
                RejectReason = "Insufficient booking purpose details.",
                ApprovedByUserId = staff.Id,
                ApprovedAt = new DateTime(2026, 7, 6, 12, 0, 0),
                CreatedAt = new DateTime(2026, 7, 6, 11, 45, 0)
            }
        };

        foreach (var booking in sampleBookings)
        {
            var exists = await dbContext.BookingRequests.AnyAsync(x => x.Purpose == booking.Purpose);
            if (!exists)
            {
                await dbContext.BookingRequests.AddAsync(booking);
            }
        }

        var sampleNotifications = new List<Notification>
        {
            new Notification
            {
                UserId = user.Id,
                Message = "Booking #1 has been created and is pending approval.",
                RelatedBookingRequestId = 1,
                CreatedAt = new DateTime(2026, 7, 6, 8, 5, 0)
            },
            new Notification
            {
                UserId = user.Id,
                Message = "Booking #3 has been approved.",
                RelatedBookingRequestId = 3,
                IsRead = true,
                CreatedAt = new DateTime(2026, 7, 6, 9, 5, 0)
            },
            new Notification
            {
                UserId = user.Id,
                Message = "Booking #5 has been rejected.",
                RelatedBookingRequestId = 5,
                CreatedAt = new DateTime(2026, 7, 6, 10, 5, 0)
            },
            new Notification
            {
                UserId = staff.Id,
                Message = "Booking #1 waiting for approval: Normal User booked A101 at Building A - Floor 1 from 7/12/2026 8:00 AM to 7/12/2026 9:30 AM.",
                RelatedBookingRequestId = 1,
                CreatedAt = new DateTime(2026, 7, 6, 10, 15, 0)
            },
            new Notification
            {
                UserId = admin.Id,
                Message = "Booking #2 waiting for approval: Normal User booked M301 at Building C - Floor 3 from 7/13/2026 9:00 AM to 7/13/2026 11:00 AM.",
                RelatedBookingRequestId = 2,
                CreatedAt = new DateTime(2026, 7, 6, 10, 20, 0)
            }
        };

        foreach (var notification in sampleNotifications)
        {
            var exists = await dbContext.Notifications.AnyAsync(x =>
                x.UserId == notification.UserId &&
                x.Message == notification.Message);

            if (!exists)
            {
                await dbContext.Notifications.AddAsync(notification);
            }
        }

        await dbContext.SaveChangesAsync();
    }
}
