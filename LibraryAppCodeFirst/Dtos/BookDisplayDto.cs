using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Dtos;

public class BookDisplayDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Edition { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int NumberOfPages { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorNationality { get; set; } = string.Empty;
    public string PublisherName { get; set; } = string.Empty;
    public string PublisherAddress { get; set; } = string.Empty;
    public string PublisherEmail { get; set; } = string.Empty;
    public string PublisherWebsite { get; set; } = string.Empty;
    public string AuthorBiography { get; set; } = string.Empty;
}
