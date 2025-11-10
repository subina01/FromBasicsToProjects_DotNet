using LibraryManagementSystem.Enums;
using LibraryManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models;

public abstract class Member : IMember
{
    public int MemberId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public MemberType Type { get; set; }
    public List<string> BorrowedBooks { get; set; }
    public abstract int MaxBooksAllowed { get; }
    public int BorrowedBooksCount => BorrowedBooks.Count;

    private static int _nextId = 1;

    public Member(string name, string email, MemberType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Valid email is required");

        MemberId = _nextId++;
        Name = name;
        Email = email;
        Type = type;
        BorrowedBooks = new List<string>();
    }

    public virtual bool CanBorrowBooks()
    {
        return BorrowedBooksCount < MaxBooksAllowed;
    }

    public virtual void BorrowBook(Book book)
    {
        if (!CanBorrowBooks())
            throw new InvalidOperationException("Member has reached borrowing limit");

        BorrowedBooks.Add(book.ISBN);
    }

    public virtual void ReturnBook(Book book)
    {
        BorrowedBooks.Remove(book.ISBN);
    }

    public abstract decimal CalculateFine(DateTime returnDate, DateTime dueDate);

    public override string ToString()
    {
        return $"ID: {MemberId}\n" +
               $"Name: {Name}\n" +
               $"Type: {Type}\n" +
               $"Books Borrowed: {BorrowedBooksCount}/{MaxBooksAllowed}\n" +
               $"Email: {Email}\n";
    }
}