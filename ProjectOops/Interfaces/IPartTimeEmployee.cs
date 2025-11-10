using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Interfaces;

/// <summary>
/// Interface for part-time employees
/// </summary>
public interface IPartTimeEmployee : IEmployee
{
    int HoursWorked { get; }
    decimal HourlyRate { get; }
}