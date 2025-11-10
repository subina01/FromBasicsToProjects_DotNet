using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops.Interfaces;

/// <summary>
/// Interface for contract employees
/// </summary>
public interface IContractEmployee : IEmployee
{
    int ContractMonths { get; }
}