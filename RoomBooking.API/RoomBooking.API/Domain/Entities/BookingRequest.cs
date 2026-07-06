using RoomBooking.API.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Domain.Entities
{
    public class BookingRequest
    {
        public int BookingRequestId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int RoomId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int ParticipantCount { get; set; }

        [Required]
        [MaxLength(255)]
        public string Purpose { get; set; } = string.Empty;

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        [MaxLength(255)]
        public string? RejectReason { get; set; }

        public string? ApprovedByUserId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;

        public ApplicationUser? ApprovedByUser { get; set; }

        public Room Room { get; set; } = null!;
    }
}
