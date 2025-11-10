using ProjectOops.Interfaces;
using ProjectOops.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectOops.InputValidator;
namespace ProjectOops;

public static class EmployeeIO
{
    /// <summary>
    /// Method to read common employee info: Name, Department, and optionally Base Salary.
    /// </summary>
    /// <param name="includeBaseSalary">Parameter to show the requirement of basesalary input , has default value true, if not passed false  by calling method. </param>
    /// <returns> name, department and basesalary if includeBaseSalary is passed true.</returns>
    public static (string Name, string Department, decimal BaseSalary) ReadCommonEmployeeInfo(bool includeBaseSalary = true)
    {
        var name = ReadString("Enter Name: ");
        var dept = ReadDepartment().ToString();
        decimal baseSalary = 0;

        if (includeBaseSalary)
            baseSalary = ReadDecimal("Enter Base Salary: ");

        return (name, dept, baseSalary);
    }

    /// <summary>
    /// Method to create FullTimeEmployee object by reading user inputs.
    /// </summary>
    /// <returns>FullTimeEmployee object with name, departmet, baseSalary and bonus</returns>
    public static FullTimeEmployee CreateFullTimeEmployee()
    {
        var (name, dept, baseSalary) = ReadCommonEmployeeInfo();
        var bonus = ReadDecimal("Enter Bonus: ");
        return new FullTimeEmployee(name, dept, baseSalary, bonus);
    }

    /// <summary>
    /// Method to create PartTimeEmployee object by reading user inputs.
    /// </summary>
    /// <returns>CreatePartTimeEmployee object with name, departmet, hours and rate</returns>
    public static PartTimeEmployee CreatePartTimeEmployee()
    {
        var (name, dept, _) = ReadCommonEmployeeInfo(includeBaseSalary: false);
        var hours = ReadInt("Enter Hours Worked: ");
        var rate = ReadDecimal("Enter Hourly Rate: ");
        return new PartTimeEmployee(name, dept, hours, rate);
    }

    /// <summary>
    /// Method to create ContractEmployee object by reading user inputs.
    /// </summary>
    /// <returns>CreateContractEmployee object with name, departmet, months and monthlyrate </returns>
    public static ContractEmployee CreateContractEmployee()
    {
        var (name, dept, monthlyRate) = ReadCommonEmployeeInfo();
        var months = ReadInt("Enter Contract Months: ");
        return new ContractEmployee(name, dept, monthlyRate, months);
    }

    /// <summary>
    /// Method to display details of all employees in the provided collection.
    /// </summary>
    /// <param name="employees">Collection of all employees that you want to display.</param>
    public static void ShowAllEmployees(IEnumerable<IEmployee> employees)
    {
        Console.WriteLine("\n===== Employee List =====");
        if (!employees.Any())
        {
            Console.WriteLine("No employees found!");
            return;
        }

        var groupedEmployees = employees
        .GroupBy(e => e.GetType().Name)
        .OrderBy(g => g.Key);

        foreach (var group in groupedEmployees)
        {
            Console.WriteLine($"\n--- {group.Key}s ---");
            int count = 1;
            foreach (var employee in group)
            {
                Console.Write($"{count}. ");
                employee.ShowDetails();
                count++;
            }
        }
    }
}