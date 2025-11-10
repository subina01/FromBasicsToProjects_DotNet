using LibraryManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models;

public class StudentMember : Member
{
    public override int MaxBooksAllowed => 3;

    public StudentMember(string name, string email)
        : base(name, email, MemberType.Student)
    {
    }
    public override decimal CalculateFine(DateTime returnDate, DateTime dueDate)
    {
        if (returnDate <= dueDate)
            return 0;

        int overdueDays = (returnDate - dueDate).Days;
        return overdueDays * 50;
    }
}