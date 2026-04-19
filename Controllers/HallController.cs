using Cinma.Models;
using Cinma.Repos.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinma.Controllers
{
    public class HallController : Controller
    {
        readonly IHallRepo Db;
        public HallController(IHallRepo db)
        {
            Db = db;
        }
        public ActionResult Index()
        {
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
        public ActionResult Create(Hall hall)
        {
            if (ModelState.IsValid)
            {
                Db.Add(hall);
                Db.Save();
                return RedirectToAction("Index");
            }
            return View(hall);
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
        public ActionResult Edit(Hall hall)
        {
            if (ModelState.IsValid)
            {
                Db.Update(hall);
                Db.Save();
                return RedirectToAction("Index");
            }
            return View(hall);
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
        public ActionResult Delete(Hall hall)
        {
            if (ModelState.IsValid)
            {
                Db.Delete(hall);
                Db.Save();
                return RedirectToAction("Index");
            }
            return View(hall);
        }
    }
}
