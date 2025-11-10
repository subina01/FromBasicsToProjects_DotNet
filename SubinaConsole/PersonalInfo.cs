using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using SubinaConsole.Enums;
using SubinaConsole.Models;

namespace SubinaConsole;

public static class PersonalInfo
{
    /// <summary>
    /// Gets personal information from the user via console input.
    /// </summary>
    public static void GetInfo(out PersonalInformation info)
    {
        string? name;
        do
        {
            Console.Write("Enter your name: ");
            name = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(name));

        string? userAge;
        int age;
        do
        {
            Console.Write("Enter your age: ");
            userAge = Console.ReadLine();
        } while (!int.TryParse(userAge, out age) || age < 0 || age > 100);
        age = int.Parse(userAge ?? "0");

        Console.Write("Enter your email: ");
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

        Console.Write("Enter your phone number: ");
        string? phoneNumber;
        string phnoneInput;
        do
        {
            phnoneInput = Console.ReadLine() ?? "";
            if (IsValidPhone(phnoneInput))
            {
                phoneNumber = phnoneInput;
                break;
            }
            else
            {
                Console.Write("Invalid phone number. Please enter a valid phone number: ");
            }
        } while (true);

        Console.WriteLine("Select your city:");
        for (int i = 0; i < Enum.GetValues(typeof(Cities)).Length; i++)
        {
            Console.WriteLine($"{i + 1}.{(Cities)i}");
        }

        int cityChoice;
        while (true)
        {
            string? cityInput = Console.ReadLine();
            if (int.TryParse(cityInput, out cityChoice))
            {
                break;
            }
            else
            {
                Console.Write("Invalid input. Please enter a number corresponding to your city: ");
            }
        }

        if (cityChoice < 1 || cityChoice > Enum.GetValues(typeof(Cities)).Length)
        {
            cityChoice = 6;
        }
        Cities city = (Cities)(cityChoice - 1);

        Console.WriteLine("Select your occupation:");
        for (int i = 0; i < Enum.GetValues(typeof(Occupations)).Length; i++)
        {
            Console.WriteLine($"{i + 1}. {(Cities)i}");
        }

        int occupationChoice;
        while (true)
        {
            string? occupationInput = Console.ReadLine();
            if (int.TryParse(occupationInput, out occupationChoice))
            {
                break;
            }
            else
            {
                Console.Write("Invalid input. Please enter a number corresponding to your occupation: ");
            }
        }

        if (occupationChoice < 1 || occupationChoice > Enum.GetValues(typeof(Occupations)).Length)
        {
            occupationChoice = 6;
        }
        Occupations occupation = (Occupations)(occupationChoice - 1);

        info = new PersonalInformation(name, age, email, phoneNumber, city, occupation);
    }

    /// <summary>
    /// Gets all users and their information, and provides options to add new users or display all users.
    /// </summary>
    public static void Getallusers()
    {
        List<PersonalInformation> users = new();

        Console.WriteLine("\n*=======Personal Information Collector=========*");

        while (true)
        {
            Console.WriteLine("\n1. Add User\n2. Display All Users\nType exit to exit.\nEnter your choice: ");
            string ch;
            string choice;
            do 
            {
                ch = Console.ReadLine() ?? "0";
                choice = ch.ToLower();
                if (choice != "1" && choice != "2" && choice != "exit")
                {
                    Console.Write("Invalid choice. Please enter 1, 2, or 'exit': ");
                }
                if (choice.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the program. Goodbye!");
                    return;
                }
            } while (choice != "1" && choice != "2" && choice != "exit");

            Action choose = choice.ToLower() switch
            {
                "1" => () =>
                {
                    GetInfo(out PersonalInformation info);
                    users.Add(info);
                    Console.WriteLine("User added successfully!\n");
                }
                ,
                "2" => () =>
                {
                    if (users.Count == 0)
                    {
                        Console.WriteLine("No users to display.\n");
                    }
                    else
                    {
                        DisplayAllUsers(users);
                    }
                }
                ,
                _ => () => {  }
                ,
            };
            choose();    
        }
    }

    /// <summary>
    /// Checks if the provided string is a valid email address.
    /// </summary>
    /// <returns>returns bool value if the email is valid</returns>
    public static bool IsValidEmail(string str)
    {
        if (String.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Email cannot be null or empty");
        }

        int atIndex = str.IndexOf('@');
        int dotIndex = str.LastIndexOf('.');

        return ((atIndex > 0) && (dotIndex > atIndex + 1 )&& (dotIndex < str.Length - 1));
    }

    /// <summary>
    /// Checks if the provided string is a valid phone number.
    /// </summary>
    /// <returns>Returns bool value if the phone number is valid</returns>
    public static bool IsValidPhone(string str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Phone number cannot be null or empty");
        }

        if ((str.Length != 10) || (str[0] != '9'))
        {
            return false;
        }

        return str.All(char.IsDigit);
    }

    /// <summary>
    /// Displays personal information to the console.
    /// </summary>
    /// <param name="info">Gets the personal info of the user</param>
    public static void DisplayInfo(PersonalInformation info)
    {
        Console.WriteLine("*-------Personal Information---------*");
        Console.WriteLine($"\tName: {info.Name}\t");
        Console.WriteLine($"\tAge: {info.Age}\t");
        Console.WriteLine($"\tEmail: {info.Email} \t");
        Console.WriteLine($"\tPhone Number: {info.PhoneNumber} \t");
        Console.WriteLine($"\tCity: {info.City} \t");
        Console.WriteLine($"\tOccupation: {info.Occupation}  \t");
                    Console.WriteLine("*------------------------------------*");
    }

    /// <summary>
    /// Displays the information of all users in the provided list.
    /// </summary>
    /// <param name="users">A list of objects representing the users to display.</param>
    public static void DisplayAllUsers(List<PersonalInformation> users)
    {
        foreach (var user in users)
        {
            DisplayInfo(user);
        }

        DisplayStatistics(users);
    }

    /// <summary>
    /// Displays various statistics about the users in the provided list.
    /// </summary>
    /// <param name="users">List of users</param>
    public static void DisplayStatistics(List<PersonalInformation> users)
    {
        var (commonCity, cityCount) = GetMostCommonCity(users);
        var (commonOccupation, occupationCount) = GetMostCommonOccupation(users);

        Console.WriteLine("User Statistics:");
        Console.WriteLine($"Average Age:{GetAverageAge(users)}");
        Console.WriteLine($"Age Range: {GetAgeRange(users)}");
        Console.WriteLine($"Most Common City: {commonCity} (Count: {cityCount})");
        Console.WriteLine($"Most Common Occupation: {commonOccupation} (Count: {occupationCount})");
    }

    /// <summary>
    /// Calculates the average age of users in the provided list.
    /// </summary>
    /// <returns> Average age of listed users </returns>
    public static double GetAverageAge(List<PersonalInformation> users)
    {
        if (users == null || users.Count == 0)
        {
            return 0;
        }
        else
        {
            return users.Average(u => u.Age);
        }
    }

    /// <summary>
    /// Calculates the age range (minimum and maximum age) of users in the provided list.
    /// </summary>
    /// <returns>Maximum and minimum age among all users </returns>
    public static (int MinAge, int MaxAge) GetAgeRange(List<PersonalInformation> users)
    {
        if (users == null || users.Count == 0)
        {
            return (0, 0);
        }

        return (users.Min(u => u.Age), users.Max(u => u.Age));
    }

    /// <summary>
    /// Calulates most common city or occupation and its count.
    /// </summary>
    /// <returns>Returns most common city or occupation and its count if found otherwise returns null and 0</returns>
    public static (Cities? City, int Count) GetMostCommonCity(List<PersonalInformation> users)
    {
        if (users == null || users.Count == 0)
            return (null, 0);

        var query = users.GroupBy(u => u.City)
                         .Select(g => new { City = g.Key, Count = g.Count() })
                         .OrderByDescending(x => x.Count)
                         .ToList();

        if ((query.Count == 0) || (query.Count > 1 && query[0].Count == query[1].Count))
            return (null, 0);

        return (query[0].City, query[0].Count);
    }

    /// <summary>
    /// Calulates the most common occupation and its count
    /// </summary>
    /// <returns> returns most common occupation and its count and returns zero and null if there is no common occupation</returns>
    public static (Occupations? Occupation, int Count) GetMostCommonOccupation(List<PersonalInformation> users)
    {
        if (users == null || users.Count == 0)
            return (null, 0);

        var query = users.GroupBy(u => u.Occupation)
                         .Select(g => new { Occupation = g.Key, Count = g.Count() })
                         .OrderByDescending(x => x.Count)
                         .ToList();

        if ((query.Count == 0) || (query.Count > 1 && query[0].Count == query[1].Count))
            return (null, 0);

        return (query[0].Occupation, query[0].Count);
    }
}
