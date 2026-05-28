using Library.Models;
using System;

namespace Library.Factories
{
    // Довгострокова фабрика — створює видачу на 30 днів
    public class LongTermLoanFactory : LoanFactory
    {
        public override Loan CreateLoan(int bookId, int memberId)
        {
            return new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.Now,
                // Довгостроковий термін — 30 днів
                DueDate = DateTime.Now.AddDays(30),
                IsReturned = false
            };
        }
    }
}