using ProjectOops.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Models;

/// <summary>
/// Class representing a generic employee.
/// </summary>
public abstract class Employee : IEmployee
{
    public string Name { get; }
    public string Department { get; }
    public decimal BaseSalary { get; protected set; } 

    protected Employee(string name, string department, decimal baseSalary)
    {
        if (string.IsNullOrWhiteSpace(name) || !name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            throw new ArgumentException("Name must contain only letters and spaces.", nameof(name));

        if (string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("Department cannot be empty.", nameof(department));

        if (baseSalary < 0)
            throw new ArgumentException("Base salary cannot be negative.", nameof(baseSalary));

        Name = name;
        Department = department;
        BaseSalary = baseSalary;
    }
    public abstract decimal CalculateSalary();
    public abstract void ShowDetails();
}