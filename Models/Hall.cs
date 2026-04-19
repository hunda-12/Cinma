using System.ComponentModel.DataAnnotations;

namespace Cinma.Models
{
    public class Hall
    {
        [Key]
        public int HallId { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<ShowTime>? ShowTimes { get; set; }
    }
}
