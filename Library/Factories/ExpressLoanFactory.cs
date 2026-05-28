using Library.Models;
using System;

namespace Library.Factories
{
    // Термінова фабрика — створює видачу на 3 дні
    public class ExpressLoanFactory : LoanFactory
    {
        public override Loan CreateLoan(int bookId, int memberId)
        {
            return new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.Now,
                // Терміновий термін — лише 3 дні
                DueDate = DateTime.Now.AddDays(3),
                IsReturned = false
            };
        }
    }
}