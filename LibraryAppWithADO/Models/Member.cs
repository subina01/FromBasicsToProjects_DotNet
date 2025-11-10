using LibraryAppWithADO.Enums;
using LibraryAppWithADO.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAppWithADO.Models;

public abstract class Member : IMember
{
    public Guid MemberId { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public string Email { get; set; }
    public MemberType Type { get; set; }
    public abstract int MaxBooksAllowed { get; }

    protected Member(string name, string email, MemberType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Valid email is required");

        Name = name;
        Email = email;
        Type = type;
    }

    public virtual bool CanBorrowBooks(int currentBorrowedCount)
    {
        return currentBorrowedCount < MaxBooksAllowed;
    }

    public abstract decimal CalculateFine(DateTime returnDate, DateTime dueDate);

    public override string ToString()
    {
        return $"ID: {MemberId}\n" +
               $"Name: {Name}\n" +
               $"Type: {Type}\n" +
               $"Email: {Email}\n";
    }
}