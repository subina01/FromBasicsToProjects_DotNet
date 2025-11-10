using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryWebCode.Models;

public class Publisher
{
    public Guid PublisherId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty ;
    public string Email { get; set; } = string .Empty ;
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
