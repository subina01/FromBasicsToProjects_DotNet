using ProjectOops.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOops;

public static class InputValidator
{
    /// <summary>
    /// Method to read a string input from the console with validation.
    /// </summary>
    /// <param name="stringInput">String to command the user</param>
    /// <returns></returns>
    public static string ReadString(string stringInput)
    {
        while (true)
        {
            Console.Write(stringInput);
            var input = FormatName(Console.ReadLine() ?? "");
            if (!string.IsNullOrWhiteSpace(input) && input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                return input;
            Console.WriteLine("Invalid input! Please enter letters only.");
        }
    }

    /// <summary>
    /// Method to read a decimal input from the console with validation.
    /// </summary>
    /// <param name="stringInput">String to command the user</param>
    /// <returns></returns>
    public static decimal ReadDecimal(string stringInput)
    {
        while (true)
        {
            Console.Write(stringInput);
            var input = Console.ReadLine() ?? "";
            if (decimal.TryParse(input, out decimal result) && result >= 0)
                return result;
            Console.WriteLine("Invalid input! Please enter a valid number.");
        }
    }

    /// <summary>
    /// Method to read an integer input from the console with validation.
    /// </summary>
    /// <param name="stringInput">String to command the user</param>
    /// <returns></returns>
    public static int ReadInt(string stringInput)
    {
        while (true)
        {
            Console.Write(stringInput);
            var input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int result) && result >= 0)
                return result;
            Console.WriteLine("Invalid input! Please enter digits only.");
        }
    }


    /// <summary>
    /// Takes a any string name as input and formats it to have the first letter capitalized and the rest in lowercase.
    /// </summary>
    /// <param name="stringInput"></param>
    /// <returns>Input in formmated way i.e MATh => Math</returns>
    public static string FormatName(string stringInput)
    {
        if (string.IsNullOrWhiteSpace(stringInput)) return string.Empty;

        return string.Join(" ", stringInput.Trim()
             .Split(' ', StringSplitOptions.RemoveEmptyEntries)
             .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
    }

    /// <summary>
    /// Method to read and return a valid Department enum value based on user selection.
    /// </summary>
    /// <returns>department value based on user selection</returns>
    public static Department ReadDepartment()
    {
        var departments = Enum.GetValues(typeof(Department));

        Console.WriteLine("Select your Department:");
        for (int i = 0; i < departments.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {departments.GetValue(i)}");
        }

        int deptChoice;
        while (true)
        {
            Console.Write("Enter your choice: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out deptChoice) && deptChoice >= 1 && deptChoice <= departments.Length)
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number corresponding to the department.");
            }
        }

        return (Department)(deptChoice - 1);
    }
}