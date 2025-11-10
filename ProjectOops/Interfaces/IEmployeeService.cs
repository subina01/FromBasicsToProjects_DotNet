using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Interfaces;

/// <summary>
/// Interface for employee services
/// </summary>
public interface IEmployeeService
{
    void AddEmployee(IEmployee employee);
    IEnumerable<IEmployee> GetAllEmployees();
}