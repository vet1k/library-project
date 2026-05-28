using System.Data.Entity;

namespace Library.Models
{
    public class LibraryContext : DbContext
    {
        public LibraryContext() : base("LibraryDb")
        {
            // Якщо модель змінилась — видаляє стару базу і створює нову
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<LibraryContext>());
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}