using Library.Filters;
using Library.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Library.Controllers
{
    public class MemberController : Controller
    {
        private LibraryContext db = new LibraryContext();

        // Переглядати читачів може тільки залогінений
        [Authorize]
        public ActionResult Index()
        {
            return View(db.Members.ToList());
        }

        [Authorize]
        public ActionResult Details(int id)
        {
            Member member = db.Members.Find(id);
            return View(member);
        }

        // Додавати може тільки адмін
        [AdminOnly]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AdminOnly]
        public ActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                member.RegisteredAt = DateTime.Now;
                db.Members.Add(member);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(member);
        }

        // Редагувати може тільки адмін
        [AdminOnly]
        public ActionResult Edit(int id)
        {
            Member member = db.Members.Find(id);
            return View(member);
        }

        [HttpPost]
        [AdminOnly]
        public ActionResult Edit(Member member)
        {
            if (ModelState.IsValid)
            {
                db.Entry(member).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(member);
        }

        // Видаляти може тільки адмін
        [AdminOnly]
        public ActionResult Delete(int id)
        {
            Member member = db.Members.Find(id);
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [AdminOnly]
        public ActionResult DeleteConfirmed(int id)
        {
            Member member = db.Members.Find(id);
            db.Members.Remove(member);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}