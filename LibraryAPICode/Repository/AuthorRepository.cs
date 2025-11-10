using LibraryAPICode.Database;
using LibraryAPICode.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Repository;

public class AuthorRepository
{
    private readonly ApplicationDbContext _context;
    public AuthorRepository(ApplicationDbContext context) => _context = context;

    public async Task<Author?> GetAuthorByIdAsync(Guid id) => await _context.Authors.FindAsync(id);

    public async Task AddAuthorAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAuthorAsync(Author author)
    {
        _context.Authors.Update(author);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAuthorAsync(Guid authorId)
    {
        var author = await _context.Authors.FindAsync(authorId);
        if (author != null)
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await _context.Authors.ToListAsync();
    }
}