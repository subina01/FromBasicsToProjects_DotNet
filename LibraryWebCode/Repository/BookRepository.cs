using LibraryWebCode.Database;
using LibraryWebCode.Dtos;
using LibraryWebCode.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryWebCode.Repository;

public class BookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BookDisplayDto>> GetAllBooksAsync()
    {
        return await _context.Books
            .Include(b => b.Author)       
            .Include(b => b.Publisher)    
            .Select(b => new BookDisplayDto
            {
                BookId = b.BookId,
                Title = b.Title,
                ISBN = b.ISBN,
                Edition = b.Edition,
                Genre = b.Genre.ToString(),
                Language = b.Language,
                PublishedYear = b.PublishedYear,
                NumberOfPages = b.NumberOfPages,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.AvailableCopies,

                AuthorName = b.Author != null ? b.Author.FullName : "",
                AuthorNationality = b.Author != null ? b.Author.Nationality : "",
                AuthorBiography = b.Author != null ? b.Author.Biography : "",
                PublisherName = b.Publisher != null ? b.Publisher.Name : "",
                PublisherAddress = b.Publisher != null ? b.Publisher.Address : "",
                PublisherEmail = b.Publisher != null ? b.Publisher.Email : "",
                PublisherWebsite = b.Publisher != null ? b.Publisher.Website : ""
            })
            .ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(Guid bookId)
    {
         return await _context.Books.Include(b => b.Author)
        .Include(b => b.Publisher)
        .FirstOrDefaultAsync(b => b.BookId == bookId);
    }

    public async Task AddBookAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBookAsync(Book book, Author author, Publisher publisher)
    {
        var existingBook = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .FirstOrDefaultAsync(b => b.BookId == book.BookId);

        if (existingBook == null)
            throw new Exception("Book not found.");

        _context.Entry(existingBook).CurrentValues.SetValues(book);

        if (existingBook.Author != null)
            _context.Entry(existingBook.Author).CurrentValues.SetValues(author);
        else
            existingBook.Author = author;

        if (existingBook.Publisher != null)
            _context.Entry(existingBook.Publisher).CurrentValues.SetValues(publisher);
        else
            existingBook.Publisher = publisher;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(Guid bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
