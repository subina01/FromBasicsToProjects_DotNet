using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubinaConsole.Enums;

namespace SubinaConsole;

public class TemperatureTracker
{
    /// <summary>
    /// Method to insert weekly temperatures.
    /// </summary>
    public static void InsertWeeklyTemp()
    {
        Console.WriteLine("\n*========Weekly Temperature Tracker========*");
        while (true)
        {
            Console.WriteLine("\n===Entering data for a new week===");
            int[] temp = new int[7];

            for (int i = 0; i < 7; i++)
            {
                Console.Write($"Enter temperature for {((Days)i)}: ");
                string input = Console.ReadLine() ?? "0";

                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the temperature tracker. Goodbye!");
                    return;
                }

                if (int.TryParse(input, out temp[i]) && temp[i] >= -100 && temp[i] <= 150)
                {
                    continue;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a temperature between -100 and 150 or 'exit'.");
                    i--;
                }
            }

            DisplayWeeklyTemperaturesAndStats(temp);
            Console.WriteLine("\nType 'exit' to quit or press Enter to enter another week.");
            if (Console.ReadLine()?.ToLower() == "exit")
            {
                Console.WriteLine("Exiting the Tracker. Goodbye!");
                break;
            }
        }
    }
    /// <summary>
    /// Method to get minimum, maximum and average temperature.
    /// </summary>
    /// <param name="temp"> array of temperature </param>
    public static void GetMinMaxAvg(int[] temp)
    {
        if (temp.Length == 0)
        {
            Console.WriteLine("No temperatures recorded.");
            return;
        }
        Console.WriteLine($"\nMinimum Temperature: {temp.Min()}");
        Console.WriteLine($"Maximum Temperature: {temp.Max()}");
        Console.WriteLine($"Average Temperature: {temp.Average()}");
    }

    /// <summary>
    /// Method to display weekly temperatures and statistics.
    /// </summary>
    /// <param name="temp">array of temperatures.</param>
    public static void DisplayWeeklyTemperaturesAndStats(int[] temp)
    {
        if (temp.Length == 0)
        {
            Console.WriteLine("No temperatures recorded.");
            return;
        }
        Console.WriteLine("\n*======== Weekly Summary ========*");

        for (int i = 0; i < 7; i++)
        {
            Console.WriteLine($"{((Days)i)}: {temp[i]}");
        }
        GetMinMaxAvg(temp);
    }
}