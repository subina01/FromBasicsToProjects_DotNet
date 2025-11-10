using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProject;

public class Validator
{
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
    /// Checks if the provided string is a valid email address.
    /// </summary>
    /// <returns>returns bool value true if the email is valid, false otherwise</returns>
    public static bool IsValidEmail(string email)
    {
        if (String.IsNullOrWhiteSpace(email))
            return false;
        
        int atIndex = email.IndexOf('@');
        int dotIndex = email.LastIndexOf('.');

        return ((atIndex > 0) && (dotIndex > atIndex + 1) && (dotIndex < email.Length - 1));
    }

    /// <summary>
    /// Checks if the provided string is a valid phone number.
    /// </summary>
    /// <returns>Returns bool value true if the phone number is valid, false otherwise</returns>
    public static bool IsValidPhone(string str)
    {
        if (string.IsNullOrWhiteSpace(str) || (str.Length != 10) || (str[0] != '9'))
            return false;

        return str.All(char.IsDigit);
    }
}
