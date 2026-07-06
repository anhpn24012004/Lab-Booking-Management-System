using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Domain.Entities
{
    public class MaintenanceSchedule
    {
        public int MaintenanceId { get; set; }

        public int RoomId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        [Required]
        [MaxLength(255)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Room Room { get; set; } = null!;
    }
}
