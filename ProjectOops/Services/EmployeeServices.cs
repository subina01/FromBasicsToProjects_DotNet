using ProjectOops.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Services;

/// <summary>
/// Service class to manage employees (Add, Retrieve, List)
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly List<IEmployee> _employees = new();
    /// <summary>
    /// Method to add an employee
    /// </summary>
    /// <param name="employee">Any class that implements IEmployee</param>
    public void AddEmployee(IEmployee employee)
    {
        if (employee == null)
            throw new ArgumentNullException(nameof(employee), "Employee cannot be null");

        _employees.Add(employee);

    }

    /// <summary>
    /// Returns all employees
    /// </summary>
    public IEnumerable<IEmployee> GetAllEmployees() => _employees;
}