using Library.Filters;
using Library.Models;
using System.Linq;
using System.Web.Mvc;

namespace Library.Controllers
{
    public class BookController : Controller
    {
        private LibraryContext db = new LibraryContext();

        // Переглядати може будь-хто
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View(db.Books.ToList());
        }

        // Переглядати деталі може будь-хто
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            Book book = db.Books.Find(id);
            return View(book);
        }

        // Додавати може тільки адмін
        [AdminOnly]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AdminOnly]
        public ActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // Редагувати може тільки адмін
        [AdminOnly]
        public ActionResult Edit(int id)
        {
            Book book = db.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        [AdminOnly]
        public ActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // Видаляти може тільки адмін
        [AdminOnly]
        public ActionResult Delete(int id)
        {
            Book book = db.Books.Find(id);
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [AdminOnly]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            db.Books.Remove(book);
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