using System.ComponentModel.DataAnnotations;

namespace Cinma.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public DateOnly ReleaseYear { get; set; }
        public List<ShowTime>? ShowTimes { get; set; }
    }
}
