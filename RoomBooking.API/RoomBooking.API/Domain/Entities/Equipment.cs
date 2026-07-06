using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Domain.Entities
{
    public class Equipment
    {
        public int EquipmentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string EquipmentName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        public ICollection<RoomEquipment> RoomEquipments { get; set; } = new List<RoomEquipment>();
    }
}
