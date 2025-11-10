using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Interfaces;

/// <summary>
/// Interface for employees
/// </summary>
public interface IEmployee
{
    string Name { get; }
    string Department { get; }
    decimal BaseSalary { get; }

    void ShowDetails();
    decimal CalculateSalary();
}