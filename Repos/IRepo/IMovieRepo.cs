using Cinma.Models;

namespace Cinma.Repos.IRepo
{
    public interface IMovieRepo
    {
        public List<Movie> GetAll();
        public Movie GetById(int id);
        public List<Movie> GetByTitle(string title);
        public void Add(Movie movie);
        public void Update(Movie movie);
        public void Delete(Movie movie);
        public void Save();
    }
}
