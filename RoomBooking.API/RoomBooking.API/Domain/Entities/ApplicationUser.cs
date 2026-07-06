using Microsoft.AspNetCore.Identity;

namespace RoomBooking.API.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

        public ICollection<BookingRequest> ApprovedBookingRequests { get; set; } = new List<BookingRequest>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
