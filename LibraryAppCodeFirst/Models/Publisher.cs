using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppCodeFirst.Models;

public class Publisher
{
    public Guid PublisherId { get; set; }
    public string Name { get; set; } = "N/A";
    public string Address { get; set; } = "N/A";
    public string Website { get; set; } = "N/A";
    public string Email { get; set; } = "N/A";
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
