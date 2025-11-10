using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubinaConsole;
public class Calculator
{
    /// <summary>
    /// Method to add two numbers
    /// </summary>
    public static long Add(long number1, long number2)
    {
        return number1 + number2;
    }

    /// <summary>
    /// Method to subtract two numbers
    /// </summary>
    public static long Subtract(long number1, long number2)
    {
        return number1 - number2;
    }

    /// <summary>
    /// Method to multiply two numbers
    /// </summary>
    public static long Multiply(long number1, long number2)
    {
        return number1 * number2;
    }

    /// <summary>
    /// Method to divide two numbers with error handling for division by zero
    /// </summary>
    public static double Divide(long number1, long number2)
    {
        if (number2 == 0)
            throw new DivideByZeroException("Cannot divide by zero.");
        return (double)number1 / number2;
    }

    /// <summary>
    /// Main method to perform calculator operations
    /// </summary>
    public static void Calculate()
    {
        Console.WriteLine("\n*========Calculator Operations========*");
        Console.WriteLine("Input two numbers to perform operations:");

        while (true)
        {
            long number1;
            string num1;
            while (true)
            {
                Console.Write("Enter First Number: ");
                num1 = Console.ReadLine() ?? "0";

                if (num1.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the calculator. Goodbye!");
                    return;
                }

                if (long.TryParse(num1, out number1))
                {
                    break;
                }
                Console.WriteLine("Invalid input. Please enter a valid integer or 'exit' to quit.");
            }

            long number2;
            string num2;
            while (true)
            {
                Console.Write("Enter Second Number: ");
                num2 = Console.ReadLine() ?? "0";

                if (num2.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the calculator. Goodbye!");
                    return;
                }

                if (long.TryParse(num2, out number2))
                {
                    break;
                }
                Console.WriteLine("Invalid input. Please enter a valid integer or 'exit' to quit.");
            }

            Console.WriteLine("\n*==========Select Operations==========*");
            Console.WriteLine("1. Addition\n2. Subtraction\n3. Multiplication\n4. Division");
            Console.Write("\nEnter your choice (1-5): ");
            int choice;
            string ch;
            do
            {
                Console.Write("Enter your choice (1-4): ");
                ch = Console.ReadLine() ?? "0";

                if (ch.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the calculator. Goodbye!");
                    return;
                }

                if (!int.TryParse(ch, out choice) || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
                }

            } while (!int.TryParse(ch, out choice) || choice < 1 || choice > 5);

            try
            {
                string calculation = choice switch
                {
                    1 => $"Result: {number1} + {number2} = {Add(number1, number2)}",
                    2 => $"Result: {number1} - {number2} = {Subtract(number1, number2)}",
                    3 => $"Result: {number1} * {number2} = {Multiply(number1, number2)}",
                    4 => $"Result: {number1} / {number2} = {Divide(number1, number2)}",
                    _ => "Invalid choice"
                };

                Console.WriteLine(calculation);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
            Console.WriteLine("\nType 'exit' to quit or press Enter to perform another calculation.");
            if (Console.ReadLine()?.ToLower() == "exit")
            {
                Console.WriteLine("Exiting the calculator. Goodbye!");
                break;
            }
        }
    }
}