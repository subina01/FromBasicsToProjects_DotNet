using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPICode.DTOs;

public class AuthorUpdateDto
{
    public string? FullName { get; set; }
    public string? Biography { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
}
