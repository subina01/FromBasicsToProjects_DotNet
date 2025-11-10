using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Models;

public class Book
{
    public Guid BookId { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public string Edition { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int NumberOfPages { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public Guid PublisherId { get; set; }
    public Guid AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    public Publisher Publisher { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}
