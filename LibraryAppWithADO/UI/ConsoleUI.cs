using LibraryAppWithADO.Enums;
using LibraryAppWithADO.Exceptions;
using LibraryAppWithADO.Interfaces;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Services;
using LibraryAppWithADO.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppWithADO.UI;

public class ConsoleUI
{
    private readonly ILibraryService _library;

    public ConsoleUI(ILibraryService library)
    {
        _library = library;
    }

    public async Task Run()
    {
        Console.WriteLine(" WELCOME TO LIBRARY MANAGEMENT SYSTEM");
        Console.WriteLine("==========================================");

        while (true)
        {
            try
            {
                DisplayMenu();
                var choice = Console.ReadLine();

                Func<Task> choose = choice switch
                {
                    "1" => AddBook,
                    "2" => RemoveBook,
                    "3" => RegisterMember,
                    "4" => BorrowBook,
                    "5" => ReturnBook,
                    "6" => _library.DisplayAllBooksAsync,
                    "7" => _library.DisplayAllMembersAsync,
                    "8" => SearchBook,
                    "9" => FindMember,
                    "0" => async () =>
                    {
                        Console.WriteLine("Thank you for using Library Management System!");
                        Environment.Exit(0);
                        await Task.CompletedTask;
                    }
                    ,
                    _ => async () =>
                    {
                        Console.WriteLine("Invalid option. Please try again.");
                        await Task.CompletedTask;
                    }
                };

                await choose();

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

    private async Task AddBook()
    {
        Console.WriteLine("\n===== ADD BOOK =====");

        string isbn = await Validator.ReadIsbnForNewBookAsync(_library, "Enter ISBN (13 digits): ");
        Console.Write("Enter Title: ");
        string title = Validator.FormatName(Console.ReadLine() ?? "");
        string author = Validator.ReadString("Enter Author: ");
        int year = Validator.ReadPublicationYear("Enter Publication Year");
        int numCopies = Validator.ReadInt("Enter number of copies to add: ");

        var book = new Book(isbn, title, author, year);
        await _library.AddBookAsync(book, numCopies);

        Console.WriteLine("Book added successfully!");
    }

    private async Task RemoveBook()
    {
        Console.WriteLine("\n===== REMOVE BOOK =====");
        string isbn = await Validator.ReadIsbnForExistingBook(_library, "Enter ISBN to remove: ");
        await _library.RemoveBookAsync(isbn);
        Console.WriteLine("Book removed successfully!");
    }

    private async Task RegisterMember()
    {
        Console.WriteLine("\n===== REGISTER MEMBER =====");

        string name = Validator.ReadString("Enter Name: ");
        string email = Validator.ReadEmail("Enter Email: ");

        MemberType type = Validator.ReadEnum<MemberType>("Select Member Type:");

        Member member = type == MemberType.Student
            ? new StudentMember(name, email)
            : new FacultyMember(name, email);

        await _library.RegisterMemberAsync(member);
        Console.WriteLine($"{name} a {type} member added successfully!");
    }

    private async Task BorrowBook()
    {
        Console.WriteLine("\n===== BORROW BOOK =====");

        string Email = Validator.ReadEmail("Enter Email ID: ");
        string isbn = await Validator.ReadIsbnForExistingBook(_library, "Enter Book ISBN: ");

        await _library.BorrowBookAsync(Email, isbn);
    }

    private async Task ReturnBook()
    {
        Console.WriteLine("\n===== RETURN BOOK =====");

        string Email = Validator.ReadEmail("Enter Email ID: ");
        string isbn = await Validator.ReadIsbnForExistingBook(_library, "Enter Book ISBN: ");

        await _library.ReturnBookAsync(Email, isbn);
        Console.WriteLine("Book returned successfully!");
    }

    private async Task SearchBook()
    {
        Console.WriteLine("\n===== SEARCH BOOK =====");
        string isbn = Validator.ReadIsbnFormatOnly("Enter ISBN to search: ");
        var book = await _library.FindBookByIsbnAsync(isbn);

        if (book != null)
        {
            Console.WriteLine($"Found Book Sucessfully!");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    private async Task FindMember()
    {
        Console.WriteLine("\n===== FIND MEMBER =====");
        string email = Validator.ReadEmail("Enter Member Email: ");
        var member = await _library.FindMemberByEmailAsync(email);

        if (member != null)
        {
            Console.WriteLine($"Member Found Sucessfully!");
        }
        else
        {
            Console.WriteLine("Member not found.");
        }
    }
}