using Cinma.Models;
using Cinma.Repos.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinma.Controllers
{
    public class MovieController : Controller
    {
        readonly IMovieRepo Db;
        public MovieController(IMovieRepo db)
        {
            Db = db;
        }
        public ActionResult Index(string? Search)
        {
            if (Search != null)
            {
                var rs = Db.GetByTitle(Search);
                return View(rs);
            }
            var res = Db.GetAll();
            return View(res);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Movie movie)
        {
                Db.Add(movie);
                Db.Save();
                return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = Db.GetById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Movie movie)
        {
            Db.Update(movie);
            Db.Save();
            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = Db.GetById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Movie movie)
        {
            Db.Delete(movie);
            Db.Save();
            return RedirectToAction("Index");
        }
    }
}
