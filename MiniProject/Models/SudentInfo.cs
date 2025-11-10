using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject.Models;

public class StudentInfo
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; } 
    public int? Age { get; set; }
    public string[]? Courses { get; set; }
    public Dictionary<string, double>? Grades { get; set; }

    public StudentInfo(string? name, string? email, string? phone, string? address, int? age, string[]? courses, Dictionary<string, double>? grades)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
        Age = age;
        Courses = courses;
        Grades = grades; 
    }

}
