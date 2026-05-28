using Library.Models;

namespace Library.Factories
{
    // Інтерфейс — правила які повинна виконувати кожна фабрика
    public interface ILoanFactory
    {
        Loan CreateLoan(int bookId, int memberId);
    }
}