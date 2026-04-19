using Cinma.Models;
using Cinma.Repos.IRepo;
using System;

namespace Cinma.Repos.Repo
{
    public class HallRepo : IHallRepo
    {
        readonly AppDbContext Db;
        public HallRepo(AppDbContext db)
        {
            Db = db;
        }
        public void Add(Hall hall)
        {
            Db.Halls.Add(hall);
        }

        public void Delete(Hall hall)
        {
            Db.Halls.Remove(hall);
        }

        public List<Hall> GetAll()
        {
            return Db.Halls.ToList();
        }

        public Hall GetById(int id)
        {
            return Db.Halls.Where(o => o.HallId == id).FirstOrDefault();
        }

        public void Save()
        {
            Db.SaveChanges();
        }

        public void Update(Hall hall)
        {

            Db.Halls.Update(hall);
        }
    }
}
