using ProjectOops.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectOops.Models;

/// <summary>
/// Class representing a full-time employee.
/// </summary>
public class FullTimeEmployee : Employee, IFullTimeEmployee
{
    public decimal Bonus { get; }

    public FullTimeEmployee(
        string name,
        string department,
        decimal baseSalary,
        decimal bonus) 
        : base(name, department, baseSalary)
    {
        if (bonus < 0)
            throw new ArgumentException("Bonus cannot be negative.", nameof(bonus));

        Bonus = bonus;
    }

    /// <summary>
    /// Method to calculate the salary of the full-time employee, including bonus.
    /// </summary>
    /// <returns>Total salary of full time employee.</returns>
    public override decimal CalculateSalary() => BaseSalary + Bonus;

    /// <summary>
    /// Method to display full-time employee details.
    /// </summary>
    public override void ShowDetails()
    {
        Console.WriteLine($"\nName: {Name} \nDepartment: {Department} \nSalary: {CalculateSalary()}\n");
    }
}