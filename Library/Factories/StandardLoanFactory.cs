using Library.Models;
using System;

namespace Library.Factories
{
    // Стандартна фабрика — створює видачу на 14 днів
    public class StandardLoanFactory : LoanFactory
    {
        public override Loan CreateLoan(int bookId, int memberId)
        {
            return new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.Now,
                // Стандартний термін — 14 днів
                DueDate = DateTime.Now.AddDays(14),
                IsReturned = false
            };
        }
    }
}