using LibraryManagementSystem.Enums;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.UI;

public class ConsoleUI
{
    private readonly ILibraryService _library;

    public ConsoleUI(ILibraryService library)
    {
        _library = library;
    }

    public void Run()
    {
        Console.WriteLine(" WELCOME TO LIBRARY MANAGEMENT SYSTEM");
        Console.WriteLine("==========================================");

        while (true)
        {
            try
            {
                DisplayMenu();
                var choice = Console.ReadLine();

                Action choose = choice switch
                {
                    "1" => AddBook,
                    "2" => RemoveBook,
                    "3" => RegisterMember,
                    "4" => BorrowBook,
                    "5" => ReturnBook,
                    "6" => _library.DisplayAllBooks,
                    "7" => _library.DisplayAllMembers,
                    "8" => SearchBook,
                    "9" => FindMember,
                    "0" => () =>
                    {
                        Console.WriteLine("Thank you for using Library Management System!");
                        Environment.Exit(0);
                    }
                    ,
                    _ => () => Console.WriteLine("Invalid option. Please try again.")
                };

                choose();

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"Library Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("\n===== MENU =====");
        Console.WriteLine("1. Add Book\n" +
            "2. Remove Book\n" +
            "3. Register Member\n" +
            "4. Borrow Book\n" +
            "5. Return Book\n" +
            "6. Display All Books\n" +
            "7. Display All Members\n" +
            "8. Search Book\n" +
            "9. Find Member\n" +
            "0. Exit");
        Console.Write("\nSelect option: ");
    }

    private void AddBook()
    {
        Console.WriteLine("\n===== ADD BOOK =====");

        string isbn = Validator.ReadIsbnForNewBook(_library, "Enter ISBN (13 digits): ");
        Console.Write("Enter Title: ");
        string title = Validator.FormatName(Console.ReadLine() ?? "");
        string author = Validator.ReadString("Enter Author: ");
        int year = Validator.ReadPublicationYear("Enter Publication Year");

        var book = new Book(isbn, title, author, year);
        _library.AddBook(book);

        Console.WriteLine("Book added successfully!");
    }

    private void RemoveBook()
    {
        Console.WriteLine("\n===== REMOVE BOOK =====");
        string isbn = Validator.ReadIsbnForExistingBook(_library, "Enter ISBN to remove: ");
        _library.RemoveBook(isbn);
        Console.WriteLine("Book removed successfully!");
    }

    private void RegisterMember()
    {
        Console.WriteLine("\n===== REGISTER MEMBER =====");

        string name = Validator.ReadString("Enter Name: ");
        string email = Validator.ReadEmail("Enter Email: ");

        MemberType type = Validator.ReadEnum<MemberType>("Select Member Type:");

        Member member = type == MemberType.Student
            ? new StudentMember(name, email)
            : new FacultyMember(name, email);

        _library.RegisterMember(member);
        Console.WriteLine($"{name} a {type} member added successfully!");
    }

    private void BorrowBook()
    {
        Console.WriteLine("\n===== BORROW BOOK =====");

        int memberId = Validator.ReadInt("Enter Member ID: ");
        string isbn = Validator.ReadIsbnForExistingBook(_library, "Enter Book ISBN: ");

        _library.BorrowBook(memberId, isbn);
        Console.WriteLine("Book borrowed successfully!");
    }

    private void ReturnBook()
    {
        Console.WriteLine("\n===== RETURN BOOK =====");

        int memberId = Validator.ReadInt("Enter Member ID: ");
        string isbn = Validator.ReadIsbnForExistingBook(_library, "Enter Book ISBN: ");

        _library.ReturnBook(memberId, isbn);
        Console.WriteLine("Book returned successfully!");
    }

    private void SearchBook()
    {
        Console.WriteLine("\n===== SEARCH BOOK =====");
        string isbn = Validator.ReadIsbnFormatOnly("Enter ISBN to search: ");
        var book = _library.FindBookByIsbn(isbn);
        if (book != null)
        {
            Console.WriteLine($"Found: {book}");
            Console.Write(book.Status == BookStatus.Borrowed && book.DueDate.HasValue
                ? $" Due: {book.DueDate:yyyy-MM-dd}"
                : " Available");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    private void FindMember()
    {
        Console.WriteLine("\n===== FIND MEMBER =====");
        int memberId = Validator.ReadInt("Enter Member ID: ");
        var member = _library.FindMemberById(memberId);

        if (member != null)
        {
            Console.WriteLine($"Found: {member}");
            if (member.BorrowedBooks.Any())
                Console.WriteLine($"   Currently borrowed books: {string.Join(", ", member.BorrowedBooks)}");
        }
        else
        {
            Console.WriteLine("Member not found.");
        }
    }
}