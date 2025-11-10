using LibraryAppCodeFirst.Database;
using LibraryAppCodeFirst.Repository;
using LibraryAppCodeFirst.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryAppWithEFCore
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseSqlServer("Server=DESKTOP-NP9TQ4B\\SQLEXPRESS;Database=LibraryDatabaseManage;Trusted_Connection=True;TrustServerCertificate=True;")
        .Options;

            var context = new ApplicationDbContext(options);
            var authorRepo = new AuthorRepository(context);
            var publisherRepo = new PublisherRepository(context);
            var bookRepo = new BookRepository(context);
            var bookService = new BookService(bookRepo, authorRepo, publisherRepo);
            Application.Run(new BookForm(bookService));
        }
    }
}