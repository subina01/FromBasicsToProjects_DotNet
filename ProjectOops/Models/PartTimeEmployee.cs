using ProjectOops.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Models;

/// <summary>
/// Class representing a part-time employee.
/// </summary>
public class PartTimeEmployee : Employee, IPartTimeEmployee
{
    public int HoursWorked { get; }
    public decimal HourlyRate { get; }

    public PartTimeEmployee(string name, string department, int hoursWorked, decimal hourlyRate)
        : base(name, department, hoursWorked * hourlyRate)
    {
        if (hoursWorked < 0)
            throw new ArgumentException("Hours worked cannot be negative.", nameof(hoursWorked));

        if (hourlyRate < 0)
            throw new ArgumentException("Hourly rate cannot be negative.", nameof(hourlyRate));

        HoursWorked = hoursWorked;
        HourlyRate = hourlyRate;
    }

    /// <summary>
    /// Method to calculate the salary of the part-time employee based on hours worked and hourly rate.
    /// </summary>
    /// <returns>Total salary of parttime employee.</returns>
    public override decimal CalculateSalary() => HoursWorked * HourlyRate;

    /// <summary>
    /// Method to display part-time employee details.
    /// </summary>
    public override void ShowDetails()
    {
        Console.WriteLine($"\nName: {Name} \nDepartment: {Department} \nSalary: {CalculateSalary()}\n");
    }
}