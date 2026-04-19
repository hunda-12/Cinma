using Cinma.Models;
using Cinma.Repos.IRepo;
using System.Diagnostics.Contracts;

namespace Cinma.Repos.Repo
{
    public class BookingRepo : IBookingRepo
    {
        readonly AppDbContext Db;
        public BookingRepo(AppDbContext db)
        {
            Db = db;
        }
        public void Add(Booking booking)
        {
            Db.Bookings.Add(booking);
        }

        public void Delete(Booking booking)
        {
            Db.Bookings.Remove(booking);
        }

        public List<Booking> GetAll()
        {
            return Db.Bookings.ToList();
        }

        public Booking GetById(int id)
        {
            return Db.Bookings.Where(o => o.BookingId == id).FirstOrDefault();        }

        public void Save()
        {
            Db.SaveChanges();
        }

        public void Update(Booking booking)
        {
            Db.Bookings.Update(booking);
        }
    }
}
