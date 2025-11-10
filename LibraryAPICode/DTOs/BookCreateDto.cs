using LibraryWebCode.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.DTOs;

public class BookCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Edition { get; set; } = string.Empty;
    public Genre Genre { get; set; }
    public string Language { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int NumberOfPages { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    public List<Guid> AuthorIds { get; set; } = new();
    public Guid? PublisherId { get; set; }
}
