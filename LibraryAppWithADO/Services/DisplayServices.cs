using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppWithADO.Services;

public class DisplayService
{
    public void DisplayBorrowSuccess(string isbn, string title, Guid copyId, DateTime dueDate)
    {
        Console.WriteLine("\n===== BORROW SUCCESSFUL =====");
        Console.WriteLine($"Book ISBN: {isbn}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Borrowed Copy ID: {copyId}");
        Console.WriteLine($"Due Date: {dueDate:yyyy-MM-dd}");
    }

    public void DisplayBookDetails(string isbn, string title, string author, int year, int total, int available, int borrowed)
    {
        Console.WriteLine("\n===== BOOK DETAILS =====");
        Console.WriteLine($"ISBN: {isbn}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Year: {year}");
        Console.WriteLine($"\nTotal Copies: {total}");
        Console.WriteLine($"Available: {available}");
        Console.WriteLine($"Borrowed: {borrowed}");
    }

    public void DisplayAvailableCopies(List<Guid> copyIds)
    {
        if (copyIds.Count > 0)
        {
            Console.WriteLine("\n--- Available Copies ---");
            foreach (var copyId in copyIds)
            {
                Console.WriteLine($"  Copy ID: {copyId}");
            }
        }
    }

    public void DisplayMemberDetails(Guid memberId, string name, string email, string type, int borrowedCount, int maxAllowed)
    {
        Console.WriteLine("\n===== MEMBER DETAILS =====");
        Console.WriteLine($"ID: {memberId}");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Type: {type}");
        Console.WriteLine($"Books Borrowed: {borrowedCount}/{maxAllowed}");
        Console.WriteLine("\nBorrowed Books:");
    }

    public void DisplayBorrowedBooks(List<(Guid CopyId, string ISBN, string Title, DateTime DueDate)> borrowedBooks)
    {
        if (borrowedBooks.Count == 0)
        {
            Console.WriteLine("No books currently borrowed");
        }
        else
        {
            foreach (var book in borrowedBooks)
            {
                Console.WriteLine($"  - Copy ID: {book.CopyId}");
                Console.WriteLine($"    ISBN: {book.ISBN}");
                Console.WriteLine($"    Title: {book.Title}");
                Console.WriteLine($"    Due Date: {book.DueDate:yyyy-MM-dd}");
                Console.WriteLine();
            }
        }
    }

    public void DisplayAllBooks(List<(string ISBN, string Title, string Author, int Year, int TotalCopies, int AvailableCopies)> books)
    {
        Console.WriteLine("\n===== ALL BOOKS =====\n");
        if (books.Count == 0)
        {
            Console.WriteLine("No books found in the library.");
        }
        else
        {
            foreach (var book in books)
            {
                Console.WriteLine($"ISBN: {book.ISBN}\n" +
                                  $"Title: {book.Title}\n" +
                                  $"Author: {book.Author}\n" +
                                  $"Year: {book.Year} \n" +
                                  $"Copies: {book.AvailableCopies}/{book.TotalCopies} available\n");
            }
        }
    }

    public void DisplayAllMembers(List<(Guid MemberId, string Name, string Email, string Type, List<(Guid CopyId, string ISBN, string Title, DateTime DueDate)> BorrowedBooks)> members)
    {
        foreach (var member in members)
        {
            Console.WriteLine($"ID: {member.MemberId}");
            Console.WriteLine($"Name: {member.Name}");
            Console.WriteLine($"Email: {member.Email}");
            Console.WriteLine($"Type: {member.Type}");
            Console.WriteLine("Borrowed Books:");

            if (member.BorrowedBooks.Count == 0)
            {
                Console.WriteLine("  No books currently borrowed");
            }
            else
            {
                foreach (var book in member.BorrowedBooks)
                {
                    Console.WriteLine($"  - Copy ID: {book.CopyId}");
                    Console.WriteLine($"    ISBN: {book.ISBN}");
                    Console.WriteLine($"    Title: {book.Title}");
                    Console.WriteLine($"    Due Date: {book.DueDate:yyyy-MM-dd}");
                    Console.WriteLine();
                }
            }
            Console.WriteLine();
        }
    }
}