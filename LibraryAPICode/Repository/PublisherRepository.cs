using LibraryAPICode.Database;
using LibraryAPICode.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.Repository;

public class PublisherRepository
{
    private readonly ApplicationDbContext _context;
    public PublisherRepository(ApplicationDbContext context) => _context = context;

    public async Task<Publisher?> GetPublisherByIdAsync(Guid id) => await _context.Publishers.FindAsync(id);

    public async Task<Publisher> AddPublisherAsync(Publisher publisher)
    {
        _context.Publishers.Add(publisher);
        await _context.SaveChangesAsync();
        return publisher; 
    }

    public async Task UpdatePublisherAsync(Publisher publisher)
    {
        _context.Publishers.Update(publisher);
        await _context.SaveChangesAsync();
    }

    public async Task DeletePublisherAsync(Guid publisherId)
    {
        var publisher = await _context.Publishers.FindAsync(publisherId);
        if (publisher != null)
        {
            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Publisher>> GetAllPublishersAsync()
    {
        return await _context.Publishers.ToListAsync();
    }
}
