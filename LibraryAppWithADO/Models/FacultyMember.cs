using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryAppWithADO.Enums;

namespace LibraryAppWithADO.Models;

public class FacultyMember : Member
{
    public override int MaxBooksAllowed => 10;
    public int GraceDays { get; } = 7;

    public FacultyMember(string name, string email)
        : base(name, email, MemberType.Faculty)
    {
    }

    public override decimal CalculateFine(DateTime returnDate, DateTime dueDate)
    {
        if (returnDate <= dueDate.AddDays(GraceDays))
            return 0;

        int overdueDays = (returnDate - dueDate.AddDays(GraceDays)).Days;
        return overdueDays * 10;
    }
}