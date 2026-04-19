using Cinma.Models;

namespace Cinma.Repos.IRepo
{
    public interface IUserRepo
    {
        public List<User> GetAll();
        public User GetById(int id);
        public void Add(User user);
        public void Update(User user);
        public void Delete(User user);
        public void Save();
    }
}
