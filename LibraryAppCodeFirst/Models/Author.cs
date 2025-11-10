using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Models;

public class Author
{
    public Guid AuthorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

