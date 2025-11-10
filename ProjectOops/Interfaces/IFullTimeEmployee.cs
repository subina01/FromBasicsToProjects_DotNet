using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Interfaces;

/// <summary>
/// Interface for full-time employees
/// </summary>
public interface IFullTimeEmployee : IEmployee
{
    decimal Bonus { get; }
}