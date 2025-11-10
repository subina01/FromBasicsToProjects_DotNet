using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Application.Exceptions;

/// <summary>
/// Exception thrown when user doesn't have permission
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "Access forbidden.") : base(message)
    {
    }
}
