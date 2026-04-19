using System.ComponentModel.DataAnnotations;

namespace Cinma.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        [Phone]
        public string Phone { get; set; }
        public List<Booking>? Bookings { get; set; }
    }
}
