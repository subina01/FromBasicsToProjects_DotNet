using LibraryManagementSystem.Enums;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public class LibraryService : ILibraryService
{
    private readonly List<Book> _books;
    private readonly List<Member> _members;
    private readonly List<Transaction> _transactions;

    public LibraryService()
    {
        _books = new List<Book>();
        _members = new List<Member>();
        _transactions = new List<Transaction>();
    }

    public void AddBook(Book book)
    {
        if (book == null)
            throw new Exceptions.InvalidDataException("Book cannot be null");

        if (_books.Any(b => b.ISBN == book.ISBN))
            throw new Exceptions.InvalidDataException($"Book with ISBN {book.ISBN} already exists.");

        _books.Add(book);
    }

    public void RemoveBook(string isbn)
    {
        var book = FindBookByIsbn(isbn)
            ?? throw new BookNotFoundException(isbn);

        if (book.IsAvailable())
            throw new InvalidOperationException("Cannot remove a book that is currently borrowed.");

        _books.Remove(book);
    }

    public void RegisterMember(Member member)
    {
        if (member == null)
            throw new Exceptions.InvalidDataException("Member cannot be null");

        if (_members.Any(m => m.Email == member.Email))
            throw new Exceptions.InvalidDataException($"Member with email {member.Email} already exists.");

        _members.Add(member);
    }


    public void BorrowBook(int memberId, string isbn)
    {
        var member = FindMemberById(memberId)
            ?? throw new MemberNotFoundException(memberId);

        var book = FindBookByIsbn(isbn)
            ?? throw new BookNotFoundException(isbn);

        if (!book.IsAvailable())
            throw new BookNotAvailableException(isbn);

        if (!member.CanBorrowBooks())
            throw new BorrowLimitExceededException(memberId);

        int loanDays = member.Type == MemberType.Faculty ? 30 : 14;
        book.BorrowBook(memberId, loanDays);
        member.BorrowBook(book);

        var transaction = new Transaction(memberId, isbn, TransactionType.Borrow)
        {
            DueDate = book.DueDate
        };
        _transactions.Add(transaction);

        Console.WriteLine($"Book '{book.Title}' borrowed by {member.Name}. Due: {book.DueDate:yyyy-MM-dd}");
    }

    public void ReturnBook(int memberId, string isbn)
    {
        var member = FindMemberById(memberId)
            ?? throw new MemberNotFoundException(memberId);

        var book = FindBookByIsbn(isbn)
            ?? throw new BookNotFoundException(isbn);

        if (book.BorrowedByMemberId != memberId)
            throw new InvalidOperationException("This book was not borrowed by this member");

        DateTime returnDate = DateTime.Now;
        decimal fine = 0;

        if (book.DueDate.HasValue && returnDate > book.DueDate.Value)
        {
            fine = member.CalculateFine(returnDate, book.DueDate.Value);
        }

        book.ReturnBook();
        member.ReturnBook(book);

        var transaction = new Transaction(memberId, isbn, TransactionType.Return)
        {
            Fine = fine
        };
        _transactions.Add(transaction);

        Console.WriteLine($"Book '{book.Title}' returned by {member.Name}.");
        if (fine > 0)
            Console.WriteLine($"Fine: ${fine:F2}");
    }

    public void DisplayAllBooks()
    {
        if (!_books.Any())
        {
            Console.WriteLine("No books in the library.");
            return;
        }

        Console.WriteLine("\n===== LIBRARY BOOKS =====");
        foreach (var book in _books)
        {
            Console.WriteLine($"{book}");
            if (book.Status == BookStatus.Borrowed && book.DueDate.HasValue)
            {
                Console.Write($"Due: {book.DueDate:yyyy-MM-dd}\n");
            }
        }
        Console.WriteLine($"\nTotal Books: {_books.Count}\n");
    }

    public void DisplayAllMembers()
    {
        if (!_members.Any())
        {
            Console.WriteLine("No members registered.");
            return;
        }

        Console.WriteLine("\n===== LIBRARY MEMBERS =====");
        foreach (var member in _members)
        {
            Console.WriteLine($"{member}");
            if (member.BorrowedBooks.Any())
            {
                Console.WriteLine($"\nCurrently borrowed: {string.Join(", ", member.BorrowedBooks)}\n");
            }
        }
        Console.WriteLine($"\nTotal Members: {_members.Count}");
    }

    public Book? FindBookByIsbn(string isbn) =>
        _books.FirstOrDefault(b => b.ISBN.Equals(isbn));

    public Member? FindMemberById(int memberId) =>
        _members.FirstOrDefault(m => m.MemberId == memberId);
}