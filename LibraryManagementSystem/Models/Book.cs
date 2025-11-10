using LibraryManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models;

public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int PublicationYear { get; set; }
    public BookStatus Status { get; set; }
    public int? BorrowedByMemberId { get; set; }
    public DateTime? BorrowDate { get; set; }
    public DateTime? DueDate { get; set; }

    public Book(string isbn, string title, string author, int publicationYear)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("ISBN cannot be empty");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty");

        if (publicationYear < 1000 || publicationYear > DateTime.Now.Year)
            throw new ArgumentException("Invalid publication year");

        ISBN = isbn;
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
        Status = BookStatus.Available;
    }

    public bool IsAvailable() => Status == BookStatus.Available;

    public void BorrowBook(int memberId, int loanDays)
    {
        if (!IsAvailable())
            throw new InvalidOperationException("Book is not available for borrowing");

        Status = BookStatus.Borrowed;
        BorrowedByMemberId = memberId;
        BorrowDate = DateTime.Now;
        DueDate = DateTime.Now.AddDays(loanDays);
    }

    public void ReturnBook()
    {
        Status = BookStatus.Available;
        BorrowedByMemberId = null;
        BorrowDate = null;
        DueDate = null;
    }
    public override string ToString()
    {
        return $"ISBN: {ISBN}\n" +
               $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Year: {PublicationYear}\n" +
               $"Status: {Status}\n";
    }
}