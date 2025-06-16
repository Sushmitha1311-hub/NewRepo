using System;  // Importing the System namespace for Console functions

class Program
{
    static void Main()
    {
        // Ask the user to enter a year
        Console.Write("Enter a year: ");

        // Read the input from the user and convert it to an integer
        int year = int.Parse(Console.ReadLine());

        // Check if the year is a leap year using the leap year rules:
        // 1. If divisible by 4 and not divisible by 100
        // 2. OR if divisible by 400
        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
        {
            // If true, it's a leap year
            Console.WriteLine($"{year} is a Leap Year.");
        }
        else
        {
            // If false, it's not a leap year
            Console.WriteLine($"{year} is Not a Leap Year.");
        }
    }
}



