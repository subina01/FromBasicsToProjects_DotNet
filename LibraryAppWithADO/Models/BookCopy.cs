using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Models;

public class BookCopy
{
    public Guid CopyId { get; private set; } = Guid.NewGuid();
    public string ISBN { get; private set; } 
    public BookStatus Status { get; private set; } = BookStatus.Available;
    public int? BorrowedByMemberId { get; private set; }
    public DateTime? BorrowDate { get; private set; }
    public DateTime? DueDate { get; private set; }

    public BookCopy(string isbn)
    {
        ISBN = isbn;
    }

    public bool IsAvailable() => Status == BookStatus.Available;

    public void BorrowBook(int memberId, int loanDays)
    {
        if (!IsAvailable())
            throw new InvalidOperationException("This copy is already borrowed.");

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
}
