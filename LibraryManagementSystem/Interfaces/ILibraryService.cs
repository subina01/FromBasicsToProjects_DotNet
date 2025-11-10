using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces;

public interface ILibraryService
{
    void AddBook(Book book);
    void RemoveBook(string isbn);
    void RegisterMember(Member member);
    void BorrowBook(int memberId, string isbn);
    void ReturnBook(int memberId, string isbn);
    void DisplayAllBooks();
    void DisplayAllMembers();
    Book? FindBookByIsbn(string isbn);
    Member? FindMemberById(int memberId);
}
