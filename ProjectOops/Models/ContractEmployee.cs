using ProjectOops.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectOops.Models;

/// <summary>
/// Class representing a contract employee.
/// </summary>
public class ContractEmployee : Employee, IContractEmployee
{
    public int ContractMonths { get; }

    public ContractEmployee(string name, string department, decimal monthlyRate, int contractMonths)
        : base(name, department, monthlyRate)
    {
        if (contractMonths <= 0)
            throw new ArgumentException("Contract months must be a positive integer.", nameof(contractMonths));

        ContractMonths = contractMonths;
    }

    /// <summary>
    /// Method to calculate the total salary for the contract duration.
    /// </summary>
    /// <returns>Total salary of contract employee</returns>
    public override decimal CalculateSalary()
    {
        return BaseSalary * ContractMonths;
    }

    /// <summary>
    /// Method to display contract employee details.
    /// </summary>
    public override void ShowDetails()
    {
        Console.WriteLine($"\nName: {Name} \nDepartment: {Department} \nSalary: {CalculateSalary()}\n");
    }
}