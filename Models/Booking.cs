using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinma.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        public DateOnly BookingDate { get; set; }
        public int NumberOfSeats { get; set; }
        public User? User { get; set; }
        [ForeignKey("UserId")]
        public int? UserId { get; set; }
        public ShowTime? ShowTime { get; set; }
        [ForeignKey("ShowTimeId")]
        public int? ShowTimeId { get; set; }
    }
}
