using Cinma.Models;

namespace Cinma.Repos.IRepo
{
    public interface IHallRepo
    {
        public List<Hall> GetAll();
        public Hall GetById(int id);
        public void Add(Hall  hall);
        public void Update(Hall hall);
        public void Delete(Hall hall);
        public void Save();
    }
}
