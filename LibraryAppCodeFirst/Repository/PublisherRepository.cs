using LibraryAppCodeFirst.Database;
using LibraryAppCodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Repository;

public class PublisherRepository
{
    private readonly ApplicationDbContext _context;

    public PublisherRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Publisher?> GetPublisherByIdAsync(Guid publisherId)
        => await _context.Publishers.FindAsync(publisherId);

    public async Task<Publisher> AddPublisherAsync(Publisher publisher)
    {
        _context.Publishers.Add(publisher);
        await _context.SaveChangesAsync();
        return publisher;
    }
}
