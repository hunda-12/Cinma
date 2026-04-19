using Cinma.Models;

namespace Cinma.Repos.IRepo
{
    public interface IBookingRepo
    {
        public List<Booking> GetAll();
        public Booking GetById(int id);
        public void Add(Booking booking);
        public void Update(Booking booking);
        public void Delete(Booking booking);
        public void Save();
    }
}
