using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Enums;
/// <summary>
/// Task status enumeration
/// </summary>
public enum TaskStatus
{
    New = 1,
    InProgress = 2,
    OnHold = 3,
    InReview = 4,
    Completed = 5,
    Cancelled = 6
}


