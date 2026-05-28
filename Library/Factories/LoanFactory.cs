using Library.Models;
using System;

namespace Library.Factories
{
    // Абстрактний базовий клас — містить спільну логіку для всіх фабрик
    public abstract class LoanFactory : ILoanFactory
    {
        // Абстрактний метод — кожна фабрика реалізує по своєму
        public abstract Loan CreateLoan(int bookId, int memberId);

        // Статичний метод — повертає потрібну фабрику залежно від типу
        // Контролер викликає саме цей метод
        public static LoanFactory GetFactory(string loanType)
        {
            switch (loanType)
            {
                case "Express":
                    return new ExpressLoanFactory();
                case "LongTerm":
                    return new LongTermLoanFactory();
                default:
                    // Якщо тип не вказано — повертаємо стандартну фабрику
                    return new StandardLoanFactory();
            }
        }
    }
}