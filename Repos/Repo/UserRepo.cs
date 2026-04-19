using Cinma.Models;
using Cinma.Repos.IRepo;

namespace Cinma.Repos.Repo
{
    public class UserRepo : IUserRepo
    {
        readonly AppDbContext Db;
        public UserRepo(AppDbContext db)
        {
            Db = db;
        }
        public void Add(User user)
        {
            Db.Users.Add(user);
        }
        public void Delete(User user)
        {
            Db.Users.Remove(user);
        }

        public List<User> GetAll()
        {
            return Db.Users.ToList();
        }
        public User GetById(int id)
        {
            return Db.Users.Where(o => o.UserId == id).FirstOrDefault();
        }

        public void Save()
        {
            Db.SaveChanges();
        }

        public void Update(User user)
        {
            Db.Users.Update(user);
        }
    }
}
