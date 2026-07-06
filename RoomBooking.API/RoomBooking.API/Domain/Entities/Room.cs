using RoomBooking.API.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Domain.Entities
{
    public class Room
    {
        public int RoomId { get; set; }

        [Required]
        [MaxLength(100)]
        public string RoomName { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Location { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public RoomStatus Status { get; set; } = RoomStatus.Available;

        public int RoomTypeId { get; set; }

        public RoomType RoomType { get; set; } = null!;

        public ICollection<RoomEquipment> RoomEquipments { get; set; } = new List<RoomEquipment>();

        public ICollection<BookingRequest> BookingRequests { get; set; } = new List<BookingRequest>();

        public ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();
    }
}
