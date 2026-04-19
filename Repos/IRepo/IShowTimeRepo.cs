using Cinma.Models;

namespace Cinma.Repos.IRepo
{
    public interface IShowTimeRepo
    {
        public List<ShowTime> GetAll();
        public ShowTime GetById(int id);
        public void Add(ShowTime showtime);
        public void Update(ShowTime showtime);
        public void Delete(ShowTime showtime);
        public void Save();
    }
}
