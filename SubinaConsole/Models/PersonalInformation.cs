using SubinaConsole.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubinaConsole.Models;

/// <summary>
/// Contains personal information about an individual.
/// </summary>
public class PersonalInformation
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public Cities? City { get; set; }
    public Occupations? Occupation { get; set; }

    public PersonalInformation(string? name, int age, string? email, string? phoneNumber, Cities? city, Occupations? occupation)
    {
        Name = name;
        Age = age;
        Email = email;
        PhoneNumber = phoneNumber;
        City = city;
        Occupation = occupation;
    }

}
