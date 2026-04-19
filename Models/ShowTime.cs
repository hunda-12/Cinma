using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinma.Models
{
    public class ShowTime
    {
        [Key]
        public int ShowTimeId { get; set; }
        public DateTime StartTime { get; set; }
        public Movie? Movie { get; set; }
        [ForeignKey("MovieId")]
        public int? MovieId { get; set; }
        public Hall? Hall { get; set; }
        [ForeignKey("HallId")]
        public int? HallId { get; set; }
        public List<Booking>? Bookings { get; set; }
    }
}
