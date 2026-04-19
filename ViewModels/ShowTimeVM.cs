using Cinma.Models;

namespace Cinma.ViewModels
{
    public class ShowTimeVM
    {
        public int ShowTimeId { get; set; }
        public DateTime StartTime { get; set; }
        public int HallId { get; set; }
        public int MovieId { get; set; }
        public List<Hall>? Halls { get; set; }
        public List<Movie>? Movies { get; set; }
    }
}
