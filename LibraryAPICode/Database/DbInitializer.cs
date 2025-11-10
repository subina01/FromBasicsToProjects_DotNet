using LibraryAPICode.Models;
using LibraryWebCode.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Database;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Authors.Any())
        {
            var authors = new List<Author>
                {
                    new Author
                    {
                        AuthorId = Guid.NewGuid(),
                        FullName = "J.K. Rowling",
                        Biography = "British author, best known for the Harry Potter series.",
                        DateOfBirth = new DateTime(1965, 7, 31),
                        Nationality = "British"
                    },
                    new Author
                    {
                        AuthorId = Guid.NewGuid(),
                        FullName = "George R.R. Martin",
                        Biography = "American novelist and short story writer, best known for A Song of Ice and Fire.",
                        DateOfBirth = new DateTime(1948, 9, 20),
                        Nationality = "American"
                    }
                };

            context.Authors.AddRange(authors);
            context.SaveChanges();
        }

        // ===== Publishers =====
        if (!context.Publishers.Any())
        {
            var publishers = new List<Publisher>
                {
                    new Publisher
                    {
                        PublisherId = Guid.NewGuid(),
                        Name = "Bloomsbury Publishing",
                        Address = "London, UK",
                        Website = "https://www.bloomsbury.com",
                        Email = "contact@bloomsbury.com"
                    },
                    new Publisher
                    {
                        PublisherId = Guid.NewGuid(),
                        Name = "Bantam Books",
                        Address = "New York, USA",
                        Website = "https://www.randomhousebooks.com",
                        Email = "info@bantambooks.com"
                    }
                };

            context.Publishers.AddRange(publishers);
            context.SaveChanges();
        }

        if (!context.Books.Any())
        {
            var publisher1 = context.Publishers.FirstOrDefault(p => p.Name.Contains("Bloomsbury"));
            var publisher2 = context.Publishers.FirstOrDefault(p => p.Name.Contains("Bantam"));

            var book1 = new Book
            {
                BookId = Guid.NewGuid(),
                Title = "Harry Potter and the Philosopher's Stone",
                ISBN = "9780747532699",
                Edition = "1st",
                Genre = Genre.Fantasy,
                Language = "English",
                PublishedYear = 1997,
                NumberOfPages = 223,
                TotalCopies = 10,
                AvailableCopies = 10,
                PublisherId = publisher1?.PublisherId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var book2 = new Book
            {
                BookId = Guid.NewGuid(),
                Title = "A Game of Thrones",
                ISBN = "9780553103540",
                Edition = "1st",
                Genre = Genre.Fantasy,
                Language = "English",
                PublishedYear = 1996,
                NumberOfPages = 694,
                TotalCopies = 5,
                AvailableCopies = 5,
                PublisherId = publisher2?.PublisherId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Books.AddRange(book1, book2);
            context.SaveChanges();

            var jkRowling = context.Authors.FirstOrDefault(a => a.FullName.Contains("J.K. Rowling"));
            var grrMartin = context.Authors.FirstOrDefault(a => a.FullName.Contains("George R.R. Martin"));

            if (jkRowling != null)
            {
                context.BookAuthors.Add(new BookAuthor
                {
                    BookId = book1.BookId,
                    AuthorId = jkRowling.AuthorId
                });
            }

            if (grrMartin != null)
            {
                context.BookAuthors.Add(new BookAuthor
                {
                    BookId = book2.BookId,
                    AuthorId = grrMartin.AuthorId
                });
            }

            context.SaveChanges();
        }
    }
}