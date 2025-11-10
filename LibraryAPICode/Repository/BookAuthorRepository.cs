using LibraryAPICode.Database;
using LibraryAPICode.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Repository;

public class BookAuthorRepository
{
    private readonly ApplicationDbContext _context;
    public BookAuthorRepository(ApplicationDbContext context) => _context = context;

    public async Task AddLinkAsync(Guid bookId, Guid authorId)
    {
        var link = new BookAuthor { BookId = bookId, AuthorId = authorId };
        _context.Add(link);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveLinkAsync(Guid bookId, Guid authorId)
    {
        var link = await _context.Set<BookAuthor>().FindAsync(bookId, authorId);
        if (link != null)
        {
            _context.Remove(link);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Author>> GetAuthorsForBookAsync(Guid bookId)
    {
        return await _context.Set<BookAuthor>()
            .Where(ba => ba.BookId == bookId)
            .Select(ba => ba.Author)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksForAuthorAsync(Guid authorId)
    {
        return await _context.Set<BookAuthor>()
            .Where(ba => ba.AuthorId == authorId)
            .Select(ba => ba.Book)
            .ToListAsync();
    }
}

