using Library.Filters;
using Library.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace Library.Controllers
{
    public class LoanController : Controller
    {
        private LibraryContext db = new LibraryContext();

        // Переглядати видачі може тільки залогінений
        [Authorize]
        public ActionResult Index()
        {
            var loans = db.Loans.Include(l => l.Book).Include(l => l.Member);
            return View(loans.ToList());
        }

        [Authorize]
        public ActionResult Details(int id)
        {
            Loan loan = db.Loans.Include(l => l.Book).Include(l => l.Member)
                                .FirstOrDefault(l => l.Id == id);
            return View(loan);
        }

        // Оформляти видачу може будь-який залогінений
        [Authorize]
        public ActionResult Create()
        {
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title");
            ViewBag.MemberId = new SelectList(db.Members, "Id", "LastName");
            return View();
        }

        [HttpPost]
        [Authorize]
        public ActionResult Create(Loan loan)
        {
            if (ModelState.IsValid)
            {
                loan.LoanDate = DateTime.Now;
                loan.DueDate = DateTime.Now.AddDays(14);
                loan.IsReturned = false;
                db.Loans.Add(loan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title");
            ViewBag.MemberId = new SelectList(db.Members, "Id", "LastName");
            return View(loan);
        }

        // Повертати книгу може будь-який залогінений
        [Authorize]
        public ActionResult Return(int id)
        {
            Loan loan = db.Loans.Find(id);
            if (loan != null)
            {
                loan.IsReturned = true;
                loan.ReturnDate = DateTime.Now;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Видаляти може тільки адмін
        [AdminOnly]
        public ActionResult Delete(int id)
        {
            Loan loan = db.Loans.Include(l => l.Book).Include(l => l.Member)
                                .FirstOrDefault(l => l.Id == id);
            return View(loan);
        }

        [HttpPost, ActionName("Delete")]
        [AdminOnly]
        public ActionResult DeleteConfirmed(int id)
        {
            Loan loan = db.Loans.Find(id);
            db.Loans.Remove(loan);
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