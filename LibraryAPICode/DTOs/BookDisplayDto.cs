using LibraryAPICode.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.DTOs;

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

    public List<AuthorDto> Authors { get; set; } = new();
    public PublisherDto? Publisher { get; set; }
}
