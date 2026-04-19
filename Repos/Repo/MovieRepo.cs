using Cinma.Models;
using Cinma.Repos.IRepo;

namespace Cinma.Repos.Repo
{
    public class MovieRepo : IMovieRepo
    {
        readonly AppDbContext Db;
        public MovieRepo(AppDbContext db)
        {
            Db = db;
        }
        public void Add(Movie movie)
        {
            Db.Movies.Add(movie);
        }

        public void Delete(Movie movie)
        {
            Db.Movies.Remove(movie);
        }

        public List<Movie> GetAll()
        {
            return Db.Movies.ToList();
        }

        public Movie GetById(int id)
        {
            return Db.Movies.Where(o => o.MovieId == id).FirstOrDefault();
        }

        public List<Movie> GetByTitle(string title)
        {
            return Db.Movies.Where(o => o.Title == title).ToList();
        }

        public void Save()
        {
            Db.SaveChanges();
        }

        public void Update(Movie movie)
        {
            Db.Movies.Update(movie);
        }
    }
}
