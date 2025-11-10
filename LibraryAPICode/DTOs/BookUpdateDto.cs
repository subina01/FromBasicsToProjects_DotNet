using LibraryWebCode.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.DTOs;

public class BookUpdateDto
{
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public string? Edition { get; set; }
    public Genre? Genre { get; set; }
    public string? Language { get; set; }
    public int? PublishedYear { get; set; }
    public int? NumberOfPages { get; set; }
    public int? TotalCopies { get; set; }
    public int? AvailableCopies { get; set; }
    public List<Guid>? AuthorIds { get; set; }
    public Guid? PublisherId { get; set; }
}
