using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

using MiniProject.Models;
using static MiniProject.Validator;

namespace MiniProject;

public class GradeManagement
{
    /// <summary>
    /// Main method of Grade Management System that manages the addition and display of student information and grades.
    /// </summary>
    public static void RunGradeManagementSystem()
    {
        try
        {
            List<StudentInfo> studentsList = new();
            Console.WriteLine("\n*=======Student Grade Management System=========*");

            while (true)
            {
                Console.WriteLine("\n1. Add a new student\n2. Display all students\nType 'exit' to quit.\nEnter your choice: ");

                string choiceInput;
                string choice;
                do
                {
                    choiceInput = Console.ReadLine() ?? "0";
                    choice = choiceInput.ToLower();
                    if (choice != "1" && choice != "2" && choice != "exit")
                    {
                        Console.Write("Invalid choice. Please enter 1, 2, or 'exit': ");
                    }
                    if (choice.ToLower() == "exit")
                    {
                        Console.WriteLine("Exiting the Grade Management System. Goodbye!");
                        return;
                    }
                } while (choice != "1" && choice != "2" && choice != "exit");

                Action choose = choice switch
                {
                    "1" => () =>
                    {
                        CollectStudentInfo(out StudentInfo newStudent);
                        studentsList.Add(newStudent);
                    }
                    ,
                    "2" => () =>
                    {
                        if (studentsList.Count == 0)
                        {
                            Console.WriteLine("No students to display.\n");
                        }
                        else
                        {
                            DisplayAllStudents(studentsList);
                        }
                    }
                    ,
                    _ => () =>
                    {
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 'exit'.");
                    }
                    ,
                };
                choose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    /// <summary>
    /// Adds a new student's information and grades.
    /// </summary>
    /// <param name="studentInfo">An output parameter that will hold the newly created StudentInfo object after the method has finished executing.</param>
    public static void CollectStudentInfo(out StudentInfo studentInfo)
    {
        string? name;
        do
        {
            Console.Write("\nEnter your name: ");
            name = FormatName(Console.ReadLine() ?? "");
        } while (string.IsNullOrWhiteSpace(name));

        string? ageInput;
        int age;
        do
        {
            Console.Write("\nEnter your age: ");
            ageInput = Console.ReadLine();
        } while (!int.TryParse(ageInput, out age) || age < 0 || age > 100);

        Console.Write("\nEnter your email: ");
        string? email;
        string emailInput;
        do
        {
            emailInput = Console.ReadLine() ?? "";
            if (IsValidEmail(emailInput))
            {
                email = emailInput;
                break;
            }
            else
            {
                Console.Write("Invalid email. Please enter a valid email: ");
            }
        } while (true);

        Console.Write("\nEnter your phone number: ");
        string? phoneNumber;
        string phoneInput;
        do
        {
            phoneInput = Console.ReadLine() ?? "";
            if (IsValidPhone(phoneInput))
            {
                phoneNumber = phoneInput;
                break;
            }
            else
            {
                Console.Write("Invalid phone number. Please enter a valid phone number: ");
            }
        } while (true);

        string? address;
        do
        {
            Console.Write("\nEnter your address: ");
            address = FormatName(Console.ReadLine() ?? "");
        } while (string.IsNullOrWhiteSpace(address));

        int numOfCourses;
        do
        {
            Console.Write("\nEnter the number of subjects: \n");
        } while (!int.TryParse(Console.ReadLine(), out numOfCourses) || numOfCourses < 0);

        string[] courses = new string[numOfCourses];
        for (int i = 0; i < numOfCourses; i++)
        {
            string? courseName;
            do
            {
                Console.Write($"Enter subject {i + 1}: ");
                courseName = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(courseName));

            courses[i] = FormatName(courseName);
        }

        Dictionary<string, double> grades = new();
        Console.WriteLine("\nNow, enter grades for each subject: ");
        foreach (string subject in courses)
        {
            double grade;
            do
            {
                Console.Write($"Enter grade for {subject}: ");
            } while (!double.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100);
            grades.Add(subject, grade);
        }
        studentInfo = new StudentInfo(name, email, phoneNumber, address, age, courses, grades);
        Console.WriteLine("\nStudent information added successfully!\n");
    }

    /// <summary>
    /// Method to calculate and display the GPA based on the student's grades.
    /// </summary>
    /// <param name="studentInfo">Individual Student Information</param>
    public static void GenerateReport(StudentInfo studentInfo)
    {
        if (studentInfo == null || studentInfo.Grades == null || studentInfo.Grades.Count == 0)
        {
            Console.WriteLine("No grades available to calculate GPA.");
            return;
        }
        try
        {
            double totalGrades = studentInfo.Grades.Values.Sum();
            double percentageObtained = (totalGrades / studentInfo.Grades.Count);
            bool hasFail = studentInfo.Grades.Values.Any(mark => mark < 40);
            string gpa = hasFail ? "N/G" : percentageObtained switch
            {
                >= 90 => "A+",
                >= 80 => "A",
                >= 70 => "B+",
                >= 60 => "B",
                >= 50 => "C+",
                >= 40 => "C",
                _ => "N/G",
            };
            Console.WriteLine($"\n\tFinal Percentage: {percentageObtained:F2}%");
            Console.WriteLine($"\tGPA Calculation:{gpa}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while generating the report: {ex.Message}");
        }
    }

    /// <summary>
    /// Method to display individual student information and their grades.
    /// </summary>
    /// <param name="studentInfo">The StudentInfo object containing the details and grades of a single student.</param>
    public static void DisplayStudentInfo(StudentInfo studentInfo)
    {
        Console.WriteLine("\n*=======Student Information=========*\n");
        Console.WriteLine($"\tName: {studentInfo.Name}");
        Console.WriteLine($"\tAge: {studentInfo.Age}");
        Console.WriteLine($"\tEmail: {studentInfo.Email}");
        Console.WriteLine($"\tPhone: {studentInfo.Phone}");
        Console.WriteLine($"\tAddress: {studentInfo.Address}");
        Console.WriteLine("\n*============= Report ==============*\n");

        if (studentInfo.Grades != null)
        {
            foreach (var subjectGrade in studentInfo.Grades)
            {
                Console.WriteLine($"\t{subjectGrade.Key}: {subjectGrade.Value}");
            }
        }

        GenerateReport(studentInfo);
    }

    /// <summary>
    /// Method to display information of all students.
    /// </summary>
    /// <param name="students">List of Students</param>
    public static void DisplayAllStudents(List<StudentInfo> students)
    {
        foreach (var student in students)
        {
            DisplayStudentInfo(student);
        }
    }
}