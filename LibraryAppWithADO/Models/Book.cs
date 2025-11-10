using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Models;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int PublicationYear { get; set; }

    public Book(string isbn, string title, string author, int publicationYear)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN}\nTitle: {Title}\nAuthor: {Author}\nYear: {PublicationYear}\n";
    }
}
