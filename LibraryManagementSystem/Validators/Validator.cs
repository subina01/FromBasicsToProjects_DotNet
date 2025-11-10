using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Validators
{
    public static class Validator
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
        /// Takes a any string name as input and formats it to have the first letter capitalized and the rest in lowercase.
        /// </summary>
        /// <returns>Input in formmated way i.e MATh => Math</returns>
        public static string FormatName(string stringInput)
        {
            if (string.IsNullOrWhiteSpace(stringInput)) return string.Empty;

            return string.Join(" ", stringInput.Trim()
                 .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                 .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
        }

        /// <summary>
        /// Method to read and validate an email address from the user.
        /// </summary>
        public static string ReadEmail(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim() ?? "";

                if (IsValidEmail(input))
                    return input;

                Console.WriteLine("Invalid email format! Please enter a valid email.");
            }
        }

        /// <summary>
        /// Checks if the provided string is a valid email address.
        /// </summary>
        /// <returns>returns bool value true if the email is valid, false otherwise</returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[A-Za-z0-9]+@[A-Za-z0-9]+\.[A-Za-z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        /// <summary>
        /// Validates the format of an ISBN (13 digits, optional dashes)
        /// </summary>
        public static string ReadIsbnFormatOnly(string prompt)
        {
            string isbn;
            do
            {
                Console.Write(prompt);
                isbn = Console.ReadLine()?.Trim() ?? "";
                string normalizedIsbn = isbn.Replace("-", "");

                if (!Regex.IsMatch(normalizedIsbn, @"^\d{13}$"))
                {
                    Console.WriteLine("Invalid ISBN. It must be 13 digits (with or without dashes).");
                    isbn = "";
                    continue;
                }

                isbn = normalizedIsbn;

            } while (string.IsNullOrEmpty(isbn));

            return isbn;
        }

        /// <summary>
        /// Validates ISBN for adding a new book (checks uniqueness)
        /// </summary>
        public static string ReadIsbnForNewBook(ILibraryService library, string prompt)
        {
            string isbn;
            do
            {
                isbn = ReadIsbnFormatOnly(prompt);

                if (library.FindBookByIsbn(isbn) != null)
                {
                    Console.WriteLine("This ISBN already exists! Enter a unique ISBN.");
                    isbn = "";
                }

            } while (string.IsNullOrEmpty(isbn));

            return isbn;
        }

        /// <summary>
        /// Method to validate publication year.
        /// </summary>
        public static int ReadPublicationYear(string yearInput)
        {
            int currentYear = DateTime.Now.Year; 
            int year;

            while (true)
            {
                Console.Write($"{yearInput} (format: YYYY): ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out year) && year >= 1500 && year <= currentYear)
                {
                    return year; 
                }

                Console.WriteLine($"Invalid year! Please enter a year between 1500 and {currentYear}.");
            }
        }
        /// <summary>
        /// Validates ISBN for searching/removing/borrowing (checks format + existence)
        /// </summary>
        public static string ReadIsbnForExistingBook(ILibraryService library, string prompt)
        {
            string isbn;
            do
            {
                isbn = ReadIsbnFormatOnly(prompt);

                if (library.FindBookByIsbn(isbn) == null)
                {
                    Console.WriteLine("Book with this ISBN does not exist! Please enter a valid ISBN.");
                    isbn = "";
                }

            } while (string.IsNullOrEmpty(isbn));

            return isbn;
        }
        /// <summary>
        /// Method to read and validate integer input from the user.
        /// </summary>
        /// <param name="prompt"></param>
        public static int ReadInt(string prompt)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;
                Console.WriteLine("Invalid number! Try again.");
            }
        }
        /// <summary>
        /// Method to read and validate enum input from the user.
        /// </summary>
        /// <typeparam name="T"> Type of Enum </typeparam>
        /// <param name="prompt"> string for user input.</param>
        public static T ReadEnum<T>(string prompt) where T : Enum
        {
            var values = Enum.GetValues(typeof(T)).Cast<T>().ToArray();

            Console.WriteLine(prompt);

            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {values[i]}");
            }

            while (true)
            {
                Console.Write("Enter choice number: ");
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= values.Length)
                {
                    return values[choice - 1];
                }

                Console.WriteLine("Invalid choice. Please select a number from the list.");
            }
        }
    }
}