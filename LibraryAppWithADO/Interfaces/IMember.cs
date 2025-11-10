using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Models;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Interfaces;

public interface IMember
{
    Guid MemberId { get; }
    string Name { get; }
    string Email { get; }
    MemberType Type { get; }
    int MaxBooksAllowed { get; }
    bool CanBorrowBooks(int currentBorrowedCount);
    decimal CalculateFine(DateTime returnDate, DateTime dueDate);
}
