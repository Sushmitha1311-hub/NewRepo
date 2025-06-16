using System;

class Program
{
    static void Main() 
    {
        // Ask the user to enter a date string
        Console.Write("Enter a date : ");
        string input = Console.ReadLine();

        // Try to parse the string into a DateTime object
        if (DateTime.TryParse(input, out DateTime parsedDate))
        {
            // Print the day of the week
            Console.WriteLine("Day of the week: " + parsedDate.DayOfWeek);
        }
        else
        {
            // Show error message if input is invalid
            Console.WriteLine("Invalid date format. Please try again.");
        }
    }
}
