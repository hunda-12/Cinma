using Cinma.Models;
using Cinma.Repos.IRepo;
using Cinma.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinma.Controllers
{
    public class ShowTimeController : Controller
    {
        readonly IShowTimeRepo Db;
        readonly IHallRepo Dbh;
        readonly IMovieRepo Dbm;
        public ShowTimeController(IShowTimeRepo db, IHallRepo dbh, IMovieRepo dbm)
        {
            Db = db;
            Dbh = dbh;
            Dbm = dbm;
        }
        // GET: ShowTimeController
        public ActionResult Index()
        {
            var res = Db.GetAll();
            return View(res);
        }

        // GET: ShowTimeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ShowTimeController/Create
        public ActionResult Create()
        {
            ShowTimeVM vm = new ShowTimeVM
            {
               Halls = Dbh.GetAll(),
               Movies = Dbm.GetAll()
            };
            return View(vm);
        }

        // POST: ShowTimeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ShowTimeVM vm)
        {
            ShowTime st = new ShowTime()
            {
                HallId = vm.HallId,
                StartTime = vm.StartTime,
                MovieId = vm.MovieId,
                ShowTimeId = vm.ShowTimeId,
                
            };
            Db.Add(st);
            Db.Save();
            return RedirectToAction("Index");
        }

        // GET: ShowTimeController/Edit/5
        public ActionResult Edit(int id)
        {
            var res = Db.GetById(id);
            if (res == null)
            {
                return NotFound();
            }    
            return View(res);
        }

        // POST: ShowTimeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ShowTimeVM vm)
        {
            ShowTime st = new ShowTime()
            {
                HallId = vm.HallId,
                StartTime = vm.StartTime,
                MovieId = vm.MovieId,
                ShowTimeId = vm.ShowTimeId,
            };
            Db.Update(st);
            Db.Save();
            return RedirectToAction("Index");
        }

        // GET: ShowTimeController/Delete/5
        public ActionResult Delete(int id)
        {
            var res = Db.GetById(id);
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }

        // POST: ShowTimeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(ShowTimeVM vm)
        {
            ShowTime st = new ShowTime()
            {
                HallId = vm.HallId,
                StartTime = vm.StartTime,
                MovieId = vm.MovieId,
                ShowTimeId = vm.ShowTimeId,
            };
            Db.Delete(st);
            Db.Save();
            return RedirectToAction("Index");
        }
    }
}
