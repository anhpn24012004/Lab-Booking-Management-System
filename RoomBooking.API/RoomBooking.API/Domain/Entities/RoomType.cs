using System.ComponentModel.DataAnnotations;

namespace RoomBooking.API.Domain.Entities
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
