using Cinma.Models;
using Cinma.Repos.IRepo;

namespace Cinma.Repos.Repo
{
    public class ShowTimeRepo : IShowTimeRepo
    {
        readonly AppDbContext Db;
        public ShowTimeRepo(AppDbContext db)
        {
            Db = db;
        }
        public void Add(ShowTime showtime)
        {
            Db.ShowTimes.Add(showtime);
        }

        public void Delete(ShowTime showtime)
        {
            Db.ShowTimes.Remove(showtime);
        }

        public List<ShowTime> GetAll()
        {
            return Db.ShowTimes.ToList();
        }

        public ShowTime GetById(int id)
        {
            return Db.ShowTimes.Where(o => o.ShowTimeId == id).FirstOrDefault();
        }

        public void Save()
        {
            Db.SaveChanges();
        }

        public void Update(ShowTime showtime)
        {
           Db.ShowTimes.Update(showtime);
        }
    }
}
