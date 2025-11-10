using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Models;

namespace LibraryAppWithADO.Interfaces;

public interface ILibraryService
{
        Task AddBookAsync(Book book, int numCopies);
        Task RemoveBookAsync(string isbn);
        Task RegisterMemberAsync(Member member);
        Task BorrowBookAsync(string email, string isbn);
        Task ReturnBookAsync(string email, string isbn);
        Task DisplayAllBooksAsync();
        Task DisplayAllMembersAsync();
        Task<Book?> FindBookByIsbnAsync(string isbn);
        Task<Member?> FindMemberByEmailAsync(string email);
}