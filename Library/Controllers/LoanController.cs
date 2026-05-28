using Library.Factories;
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

        [Authorize]
        public ActionResult Create()
        {
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title");
            ViewBag.MemberId = new SelectList(db.Members, "Id", "LastName");
            ViewBag.LoanType = new SelectList(new[]
            {
                new { Value = "Standard", Text = "Стандартна (14 днів)" },
                new { Value = "Express", Text = "Термінова (3 дні)" },
                new { Value = "LongTerm", Text = "Довгострокова (30 днів)" }
            }, "Value", "Text");
            return View();
        }

        [HttpPost]
        [Authorize]
        public ActionResult Create(int bookId, int memberId, string loanType)
        {
            // Отримуємо потрібну фабрику залежно від типу
            ILoanFactory factory = LoanFactory.GetFactory(loanType);

            // Фабрика створює видачу з правильним терміном
            Loan loan = factory.CreateLoan(bookId, memberId);

            // Зберігаємо тип видачі
            loan.LoanType = loanType;

            db.Loans.Add(loan);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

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