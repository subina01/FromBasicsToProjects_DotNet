using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

public interface IMember
{
    int MemberId { get; }
    string Name { get; }
    string Email { get; }
    int MaxBooksAllowed { get; }
    int BorrowedBooksCount { get; }
    bool CanBorrowBooks();
    void BorrowBook(Book book);
    void ReturnBook(Book book);
    decimal CalculateFine(DateTime returnDate, DateTime dueDate);
}